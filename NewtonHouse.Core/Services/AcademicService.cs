#nullable disable
using Microsoft.EntityFrameworkCore;
using NewtonHouse.Core.Data;
using NewtonHouse.Core.Dtos.Academic;
using NewtonHouse.Core.Dtos.People;
using NewtonHouse.Core.Models;
using System.Data.Entity;

namespace NewtonHouse.Core.Services;

public interface IAcademicsService
{
    Task<AssessmentDto> CreateAssignmentAsync(CreateAssessmentDto dto, int staffUserId);
    Task<bool> UploadMarksAsync(int assessmentId, MarkEntryRequestDto dto, int teacherUserId);
    Task<bool> ApproveMarksAsync(int assessmentId, int staffUserId);
    Task<List<AssessmentDto>> GetPendingAssessmentsAsync(int staffUserId);
    Task<List<AssessmentDto>> GetTeacherAssessmentsAsync(int teacherUserId);
    Task CreateStudentWithParentAsync(CreateStudentWithParentDto dto);
}

public class AcademicsService(DBContext db) : IAcademicsService
{
    private readonly DBContext _db = db;

    // ------------------------------------------------------------
    // CREATE
    // ------------------------------------------------------------
    public async Task<AssessmentDto> CreateAssignmentAsync(CreateAssessmentDto dto, int staffUserId)
    {
        var staff = await _db.Staff.FirstOrDefaultAsync(s => s.UserID == staffUserId)
            ?? throw new InvalidOperationException("Staff member not found.");

        if (!await _db.Grades.AnyAsync(g => g.GradeID == dto.GradeID))
            throw new InvalidOperationException($"Grade {dto.GradeID} does not exist.");

        if (!await _db.Subjects.AnyAsync(s => s.SubjectID == dto.SubjectID))
            throw new InvalidOperationException($"Subject {dto.SubjectID} does not exist.");

        // -------- authorization --------
        var userRole = await _db.AppUsers
            .Where(u => u.UserID == staffUserId)
            .Select(u => u.UserRole)
            .FirstOrDefaultAsync();

        var isAdmin = userRole == UserRoles.Admin;
        var isHeadOrAbove = staff.JobRole is "HeadOfDepartment" or "Principal" or "VicePrincipal" or "Administrator";
        var isTeacher = staff.JobRole is "Teacher";

        if (!isAdmin && !isHeadOrAbove && !isTeacher)
            throw new UnauthorizedAccessException("You are not permitted to create assessments.");

        if (!isAdmin && staff.JobRole is not ("Principal" or "VicePrincipal" or "Administrator"))
        {
            var isHodOfSubject = await _db.StaffSubjects
                .AnyAsync(ss => ss.StaffID == staff.StaffID
                             && ss.SubjectID == dto.SubjectID
                             && ss.IsHOD);

            if (!isHodOfSubject)
            {
                var isAllocated = await _db.StaffSubjects
                    .AnyAsync(ss => ss.StaffID == staff.StaffID
                                 && ss.SubjectID == dto.SubjectID
                                 && (ss.GradeID == null || ss.GradeID == dto.GradeID));

                if (!isAllocated)
                    throw new UnauthorizedAccessException("You are not allocated to this subject/grade.");
            }
        }
        // --------------------------------

        if (dto.DueDate.HasValue && dto.DueDate < dto.AssessmentDate)
            throw new InvalidOperationException("Due date cannot be before the assessment date.");

        var assessment = new Assessment
        {
            AssessmentName = dto.AssessmentName.Trim(),
            AssessmentTypeID = dto.AssessmentTypeID,
            AssessmentStatusID = AssessmentStatusCodes.Draft,
            AssessmentDate = dto.AssessmentDate,   // DateOnly → DateOnly
            DueDate = dto.DueDate,          // DateOnly? → DateOnly?
            TotalMarks = dto.TotalMarks,
            GradeID = dto.GradeID,
            SubjectID = dto.SubjectID,
            CreatedByStaffID = staff.StaffID,
            CreatedAt = DateTime.UtcNow
        };

        _db.Assessments.Add(assessment);
        await _db.SaveChangesAsync();

        return await GetAssessmentDtoById(assessment.AssessmentID);
    }

    // ------------------------------------------------------------
    // UPLOAD MARKS
    // ------------------------------------------------------------
    public async Task<bool> UploadMarksAsync(int assessmentId, MarkEntryRequestDto dto, int teacherUserId)
    {
        var assessment = await _db.Assessments
            .Include(a => a.AssessmentResults)
            .Include(a => a.Subject)
            .FirstOrDefaultAsync(a => a.AssessmentID == assessmentId)
            ?? throw new InvalidOperationException("Assessment not found.");

        var staff = await _db.Staff.FirstOrDefaultAsync(s => s.UserID == teacherUserId)
            ?? throw new InvalidOperationException("Teacher not found.");

        var isAllocated = await _db.StaffSubjects.AnyAsync(ss =>
            ss.StaffID == staff.StaffID &&
            ss.SubjectID == assessment.SubjectID &&
            (ss.GradeID == null || ss.GradeID == assessment.GradeID));

        if (!isAllocated)
            throw new UnauthorizedAccessException("You are not allocated to this subject/grade.");

        if (dto.Marks is null || dto.Marks.Count == 0)
            throw new InvalidOperationException("No marks were provided.");

        // Students must belong to the assessment's grade
        var requestedStudentIds = dto.Marks.Select(m => m.StudentID).Distinct().ToList();
        var validStudentIds = await _db.Students
            .Where(s => s.GradeID == assessment.GradeID && requestedStudentIds.Contains(s.StudentID))
            .Select(s => s.StudentID)
            .ToListAsync();

        var invalid = requestedStudentIds.Except(validStudentIds).ToList();
        if (invalid.Count > 0)
            throw new InvalidOperationException(
                $"Some students are not in the assessment's grade: {string.Join(", ", invalid)}");

        // Validate every mark before writing
        foreach (var item in dto.Marks)
        {
            if (item.Mark.HasValue && item.Mark.Value < 0)
                throw new InvalidOperationException($"Mark for Student {item.StudentID} cannot be negative.");

            if (item.Mark.HasValue && item.Mark.Value > assessment.TotalMarks)
                throw new InvalidOperationException(
                    $"Mark for Student {item.StudentID} ({item.Mark}) exceeds total marks ({assessment.TotalMarks}).");
        }

        await using var tx = await _db.Database.BeginTransactionAsync();
        try
        {
            foreach (var item in dto.Marks)
            {
                var existing = assessment.AssessmentResults
                    .FirstOrDefault(r => r.StudentID == item.StudentID);

                if (existing is not null)
                {
                    existing.Mark = item.Mark;
                    existing.RecordedAt = DateTime.UtcNow;
                }
                else
                {
                    _db.AssessmentResults.Add(new AssessmentResult
                    {
                        AssessmentID = assessmentId,
                        StudentID = item.StudentID,
                        Mark = item.Mark,
                        RecordedAt = DateTime.UtcNow
                    });
                }
            }

            assessment.AssessmentStatusID = AssessmentStatusCodes.Marking;
            await _db.SaveChangesAsync();
            await tx.CommitAsync();
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }

        return true;
    }

    // ------------------------------------------------------------
    // APPROVE (HOD of the subject / Principal / Admin)
    // ------------------------------------------------------------
    public async Task<bool> ApproveMarksAsync(int assessmentId, int staffUserId)
    {
        var staff = await _db.Staff.FirstOrDefaultAsync(s => s.UserID == staffUserId)
            ?? throw new InvalidOperationException("Staff member not found.");

        var assessment = await _db.Assessments.FindAsync(assessmentId)
            ?? throw new InvalidOperationException("Assessment not found.");

        if (assessment.AssessmentStatusID != AssessmentStatusCodes.Marking)
            throw new InvalidOperationException("Only assessments in 'Marking' status can be approved.");

        var isAdminOrPrincipal = staff.JobRole is "Principal" or "VicePrincipal" or "Administrator";

        if (!isAdminOrPrincipal)
        {
            if (staff.JobRole != "HeadOfDepartment")
                throw new UnauthorizedAccessException("Only HOD, Principal or Administrator can approve marks.");

            var isHodOfSubject = await _db.StaffSubjects
                .AnyAsync(ss => ss.StaffID == staff.StaffID
                             && ss.SubjectID == assessment.SubjectID
                             && ss.IsHOD);

            if (!isHodOfSubject)
                throw new UnauthorizedAccessException("You are not the HOD of this subject.");
        }

        assessment.AssessmentStatusID = AssessmentStatusCodes.Published;
        await _db.SaveChangesAsync();
        return true;
    }

    // ------------------------------------------------------------
    // PENDING (scoped to HOD / principal / admin)
    // ------------------------------------------------------------
    public async Task<List<AssessmentDto>> GetPendingAssessmentsAsync(int staffUserId)
    {
        var staff = await _db.Staff.FirstOrDefaultAsync(s => s.UserID == staffUserId);
        if (staff is null) return [];

        var query = _db.Assessments
            .AsNoTracking()
            .Include(a => a.Grade)
            .Include(a => a.Subject)
            .Include(a => a.AssessmentType)
            .Include(a => a.AssessmentStatus)
            .Include(a => a.CreatedByStaff).ThenInclude(s => s.User)
            .Where(a => a.AssessmentStatusID == AssessmentStatusCodes.Marking);

        if (staff.JobRole == "HeadOfDepartment")
        {
            var subjectScope = await _db.StaffSubjects
                .Where(ss => ss.StaffID == staff.StaffID && ss.IsHOD)
                .Select(ss => ss.SubjectID)
                .ToListAsync();

            query = query.Where(a => subjectScope.Contains(a.SubjectID));
        }

        var assessments = await query.ToListAsync();
        return [.. assessments.Select(MapToDto)];
    }

    // ------------------------------------------------------------
    // TEACHER LIST (subject + grade scoped)
    // ------------------------------------------------------------
    public async Task<List<AssessmentDto>> GetTeacherAssessmentsAsync(int teacherUserId)
    {
        var staff = await _db.Staff.FirstOrDefaultAsync(s => s.UserID == teacherUserId);
        if (staff is null) return [];

        var allocations = await _db.StaffSubjects
            .Where(ss => ss.StaffID == staff.StaffID)
            .Select(ss => new { ss.SubjectID, ss.GradeID })
            .ToListAsync();

        var assessments = await _db.Assessments
            .AsNoTracking()
            .Include(a => a.Grade)
            .Include(a => a.Subject)
            .Include(a => a.AssessmentType)
            .Include(a => a.AssessmentStatus)
            .Include(a => a.CreatedByStaff).ThenInclude(s => s.User)
            .Where(a => allocations.Any(alloc =>
                alloc.SubjectID == a.SubjectID &&
                (alloc.GradeID == null || alloc.GradeID == a.GradeID)))
            .ToListAsync();

        return [.. assessments.Select(MapToDto)];
    }

    // ------------------------------------------------------------
    private async Task<AssessmentDto> GetAssessmentDtoById(int id)
    {
        var a = await _db.Assessments
            .AsNoTracking()
            .Include(x => x.Grade)
            .Include(x => x.Subject)
            .Include(x => x.AssessmentType)
            .Include(x => x.AssessmentStatus)
            .Include(x => x.CreatedByStaff).ThenInclude(s => s.User)
            .FirstOrDefaultAsync(x => x.AssessmentID == id)
            ?? throw new InvalidOperationException($"Assessment {id} not found.");

        return MapToDto(a);
    }

    private static AssessmentDto MapToDto(Assessment a) => new()
    {
        AssessmentID = a.AssessmentID,
        AssessmentName = a.AssessmentName,
        AssessmentTypeID = a.AssessmentTypeID,
        AssessmentTypeCode = a.AssessmentType?.Code,
        AssessmentTypeName = a.AssessmentType?.DisplayName,
        AssessmentStatusID = a.AssessmentStatusID,
        AssessmentStatusCode = a.AssessmentStatus?.Code,
        AssessmentStatusName = a.AssessmentStatus?.DisplayName,
        AssessmentDate = a.AssessmentDate,   // DateOnly → DateOnly
        DueDate = a.DueDate,          // DateOnly? → DateOnly?
        TotalMarks = a.TotalMarks,
        GradeID = a.GradeID,
        GradeName = $"{a.Grade?.GradeLevel} {a.Grade?.ClassSymbol}".Trim(),
        SubjectID = a.SubjectID,
        SubjectName = a.Subject?.Description ?? "Unknown Subject",
        CreatedByStaffID = a.CreatedByStaffID,
        CreatedByName = a.CreatedByStaff?.User?.FullName,
        CreatedAt = a.CreatedAt
    };

    public async Task CreateStudentWithParentAsync(CreateStudentWithParentDto dto)
    {
        // 1. Validate parent or sibling is specified
        if (string.IsNullOrWhiteSpace(dto.ExistingSiblingId) && string.IsNullOrWhiteSpace(dto.ParentEmail))
            throw new InvalidOperationException("You must either link to an existing sibling OR provide new parent details.");

        await using var tx = await _context.Database.BeginTransactionAsync();
        try
        {
            // 2. Create the student user + profile
            var studentUser = new AppUser
            {
                Username = dto.Username.Trim(),
                Email = dto.Email.Trim(),
                Firstname = dto.Firstname.Trim(),
                Lastname = dto.Lastname.Trim(),
                UserRole = UserRoles.Student,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password, workFactor: 12),
                IsActive = true,
                DateCreated = DateTime.UtcNow
            };
            _context.AppUsers.Add(studentUser);
            await _context.SaveChangesAsync();

            var student = new Student
            {
                UserID = studentUser.UserID,
                GradeID = dto.GradeID,
                DOB = dto.DOB,
                EnrolmentDate = dto.EnrolmentDate,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };
            _context.Students.Add(student);
            await _context.SaveChangesAsync();

            // 3. Find or create the parent
            int parentId;
            if (!string.IsNullOrWhiteSpace(dto.ExistingSiblingId))
            {
                // Find the parent of the sibling
                var siblingParent = await _context.Students
                    .Where(s => s.IDNumber == dto.ExistingSiblingId)
                    .SelectMany(s => s.Parents)
                    .FirstOrDefaultAsync();

                if (siblingParent is null)
                    throw new InvalidOperationException("Sibling not found or has no linked parent.");

                parentId = siblingParent.ParentID;
            }
            else
            {
                // Create new parent user
                var parentUser = new AppUser
                {
                    Username = dto.ParentUsername.Trim(),
                    Email = dto.ParentEmail.Trim(),
                    Firstname = dto.ParentFirstname.Trim(),
                    Lastname = dto.ParentLastname.Trim(),
                    UserRole = UserRoles.Parent,
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.ParentPassword, workFactor: 12),
                    IsActive = true,
                    DateCreated = DateTime.UtcNow
                };
                _context.AppUsers.Add(parentUser);
                await _context.SaveChangesAsync();

                var parent = new Parent
                {
                    UserID = parentUser.UserID,
                    Relationship = "Parent",
                    ContactNumber = dto.ParentPhone,
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true
                };
                _context.Parents.Add(parent);
                await _context.SaveChangesAsync();
                parentId = parent.ParentID;
            }

            // 4. Link parent to student via ParentStudent
            _context.ParentStudents.Add(new ParentStudent { ParentID = parentId, StudentID = student.StudentID });

            // 5. Enrol in subjects
            if (dto.SubjectIDs is { Count: > 0 })
            {
                foreach (var subjectId in dto.SubjectIDs.Distinct())
                {
                    _context.StudentSubjects.Add(new StudentSubject
                    {
                        StudentID = student.StudentID,
                        SubjectID = subjectId,
                        EnrolledOn = DateTime.UtcNow
                    });
                }
            }

            await _context.SaveChangesAsync();
            await tx.CommitAsync();
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }
    }
}