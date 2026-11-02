#nullable disable
using Microsoft.EntityFrameworkCore;
using NewtonHouse.Core.Data;
using NewtonHouse.Core.Dtos.Academic;
using NewtonHouse.Core.Models;

namespace NewtonHouse.Core.Services;

public interface IAcademicsService
{
    Task<AssessmentDto> CreateAssignmentAsync(CreateAssessmentDto dto, int staffUserId);
    Task<bool> UploadMarksAsync(int assessmentId, MarkEntryRequestDto dto, int teacherUserId);
    Task<bool> ApproveMarksAsync(int assessmentId, int staffUserId);
    Task<List<AssessmentDto>> GetPendingAssessmentsAsync(int staffUserId);
    Task<List<AssessmentDto>> GetTeacherAssessmentsAsync(int teacherUserId);
}

public class AcademicsService(DBContext db) : IAcademicsService
{
    private readonly DBContext _db = db;

    // ------------------------------------------------------------
    // CREATE ASSESSMENT (HOD & ADMIN ONLY)
    // ------------------------------------------------------------
    public async Task<AssessmentDto> CreateAssignmentAsync(CreateAssessmentDto dto, int staffUserId)
    {
        var staff = await _db.Staff
            .Include(s => s.User)
            .FirstOrDefaultAsync(s => s.UserID == staffUserId)
            ?? throw new InvalidOperationException("Staff member not found.");

        if (!await _db.Grades.AnyAsync(g => g.GradeID == dto.GradeID))
            throw new InvalidOperationException($"Grade {dto.GradeID} does not exist.");

        if (!await _db.Subjects.AnyAsync(s => s.SubjectID == dto.SubjectID))
            throw new InvalidOperationException($"Subject {dto.SubjectID} does not exist.");

        var role = staff.User.UserRole;

        if (role == UserRoles.Admin)
        {
            // GLOBAL ACCESS: Admin can create for any grade/subject
        }
        else if (role == UserRoles.HeadOfDepartment)
        {
            // RESTRICTED: HOD must be the HOD of the subject they are creating for
            var isHod = await _db.StaffSubjects.AnyAsync(ss =>
                ss.StaffID == staff.StaffID && ss.SubjectID == dto.SubjectID && ss.IsHOD);

            if (!isHod)
                throw new UnauthorizedAccessException("You are not the HOD of this subject.");
        }
        else
        {
            // Teachers cannot create assessments
            throw new UnauthorizedAccessException("Only HODs and Admins can create assessments.");
        }

        // NOTE: DueDate is optional. When it is provided, ensure it is not before AssessmentDate.
        if (dto.DueDate.HasValue && dto.DueDate.Value < dto.DueDate)
            throw new InvalidOperationException("Due date cannot be before the assessment date.");

        var assessment = new Assessment
        {
            Title = dto.Title.Trim(),
            AssessmentTypeID = dto.AssessmentTypeID,
            AssessmentStatusID = AssessmentStatusCodes.Draft,
            DueDate = dto.DueDate,
            TotalMark = dto.TotalMark,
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
    // UPLOAD MARKS (Teacher & HOD)
    // ------------------------------------------------------------
    public async Task<bool> UploadMarksAsync(int assessmentId, MarkEntryRequestDto dto, int teacherUserId)
    {
        var assessment = await _db.Assessments
            .Include(a => a.AssessmentResults)
            .FirstOrDefaultAsync(a => a.AssessmentID == assessmentId)
            ?? throw new InvalidOperationException("Assessment not found.");

        var staff = await _db.Staff.Include(s => s.User).FirstOrDefaultAsync(s => s.UserID == teacherUserId)
            ?? throw new InvalidOperationException("Staff member not found.");

        if (staff.User.UserRole != UserRoles.Admin)
        {
            var allocation = await _db.StaffSubjects.FirstOrDefaultAsync(ss =>
                ss.StaffID == staff.StaffID &&
                ss.SubjectID == assessment.SubjectID &&
                ss.GradeID == assessment.GradeID);

            if (allocation == null)
                throw new UnauthorizedAccessException("You are not allocated to this subject/grade.");

            var requestedStudentIds = dto.Marks.Select(m => m.StudentID).Distinct().ToList();

            // Students in the teacher's group, in the assessment's grade.
            // Student has ClassID (not GradeID); navigate via Class to reach the Grade.
            var validStudentIds = await _db.StudentSubjects
                .Where(ss => ss.SubjectID == assessment.SubjectID
                          && ss.Student.Class.GradeID == assessment.GradeID
                          && (allocation.GroupName == null || ss.GroupName == allocation.GroupName)
                          && requestedStudentIds.Contains(ss.StudentID))
                .Select(ss => ss.StudentID)
                .ToListAsync();

            var invalidStudents = requestedStudentIds.Except(validStudentIds).ToList();
            if (invalidStudents.Any())
                throw new UnauthorizedAccessException("You are trying to enter marks for students outside your class group.");
        }

        if (dto.Marks is null || dto.Marks.Count == 0)
            throw new InvalidOperationException("No marks were provided.");

        foreach (var item in dto.Marks)
        {
            if (item.Mark.HasValue && (item.Mark.Value < 0 || item.Mark.Value > assessment.TotalMark))
                throw new InvalidOperationException($"Mark for Student {item.StudentID} is out of bounds (0 to {assessment.TotalMark}).");
        }

        await using var tx = await _db.Database.BeginTransactionAsync();
        try
        {
            foreach (var item in dto.Marks)
            {
                var existing = assessment.AssessmentResults.FirstOrDefault(r => r.StudentID == item.StudentID);
                if (existing is not null)
                {
                    existing.Mark = item.Mark;
                }
                else
                {
                    _db.AssessmentResults.Add(new AssessmentResult
                    {
                        AssessmentID = assessmentId,
                        StudentID = item.StudentID,
                        Mark = item.Mark
                    });
                }
            }

            // Flip status to Marking so the HOD knows it's ready for approval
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
    // APPROVE MARKS (HOD & ADMIN ONLY)
    // ------------------------------------------------------------
    public async Task<bool> ApproveMarksAsync(int assessmentId, int staffUserId)
    {
        var staff = await _db.Staff.Include(s => s.User).FirstOrDefaultAsync(s => s.UserID == staffUserId)
            ?? throw new InvalidOperationException("Staff member not found.");
        var assessment = await _db.Assessments.FindAsync(assessmentId)
            ?? throw new InvalidOperationException("Assessment not found.");

        if (staff.User.UserRole != UserRoles.Admin)
        {
            if (staff.User.UserRole != UserRoles.HeadOfDepartment)
                throw new UnauthorizedAccessException("Only HODs or Admins can approve marks.");

            var isHod = await _db.StaffSubjects.AnyAsync(ss =>
                ss.StaffID == staff.StaffID && ss.SubjectID == assessment.SubjectID && ss.IsHOD);

            if (!isHod)
                throw new UnauthorizedAccessException("You are not the HOD of this subject.");
        }

        assessment.AssessmentStatusID = AssessmentStatusCodes.Published;
        await _db.SaveChangesAsync();
        return true;
    }

    // ------------------------------------------------------------
    // PENDING APPROVALS (HOD Dashboard)
    // ------------------------------------------------------------
    public async Task<List<AssessmentDto>> GetPendingAssessmentsAsync(int staffUserId)
    {
        var staff = await _db.Staff.Include(s => s.User).FirstOrDefaultAsync(s => s.UserID == staffUserId);
        if (staff is null) return [];

        var query = _db.Assessments.AsNoTracking()
            .Include(a => a.Grade).Include(a => a.Subject)
            .Include(a => a.AssessmentType).Include(a => a.AssessmentStatus)
            .Include(a => a.CreatedByStaff).ThenInclude(s => s.User)
            .Where(a => a.AssessmentStatusID == AssessmentStatusCodes.Marking);

        if (staff.User.UserRole == UserRoles.HeadOfDepartment)
        {
            var subjectScope = await _db.StaffSubjects
                .Where(ss => ss.StaffID == staff.StaffID && ss.IsHOD)
                .Select(ss => ss.SubjectID).ToListAsync();
            query = query.Where(a => subjectScope.Contains(a.SubjectID));
        }

        var assessments = await query.ToListAsync();
        return [.. assessments.Select(MapToDto)];
    }

    // ------------------------------------------------------------
    // TEACHER LIST (My Classes)
    // ------------------------------------------------------------
    public async Task<List<AssessmentDto>> GetTeacherAssessmentsAsync(int teacherUserId)
    {
        var staff = await _db.Staff.Include(s => s.User).FirstOrDefaultAsync(s => s.UserID == teacherUserId);
        if (staff is null) return [];

        var query = _db.Assessments.AsNoTracking()
            .Include(a => a.Grade).Include(a => a.Subject)
            .Include(a => a.AssessmentType).Include(a => a.AssessmentStatus)
            .Include(a => a.CreatedByStaff).ThenInclude(s => s.User)
            .AsQueryable();

        if (staff.User.UserRole != UserRoles.Admin)
        {
            var allocations = await _db.StaffSubjects
                .Where(ss => ss.StaffID == staff.StaffID)
                .Select(ss => new { ss.SubjectID, ss.GradeID }).ToListAsync();

            query = query.Where(a => allocations.Any(alloc =>
                alloc.SubjectID == a.SubjectID &&
                (alloc.GradeID == null || alloc.GradeID == a.GradeID)));
        }

        var assessments = await query.ToListAsync();
        return [.. assessments.Select(MapToDto)];
    }

    // ------------------------------------------------------------
    private async Task<AssessmentDto> GetAssessmentDtoById(int id)
    {
        var a = await _db.Assessments.AsNoTracking()
            .Include(x => x.Grade).Include(x => x.Subject)
            .Include(x => x.AssessmentType).Include(x => x.AssessmentStatus)
            .Include(x => x.CreatedByStaff).ThenInclude(s => s.User)
            .FirstOrDefaultAsync(x => x.AssessmentID == id)
            ?? throw new InvalidOperationException($"Assessment {id} not found.");
        return MapToDto(a);
    }

    private static AssessmentDto MapToDto(Assessment a) => new()
    {
        AssessmentID = a.AssessmentID,
        Title = a.Title,
        AssessmentTypeID = a.AssessmentTypeID,
        AssessmentTypeCode = a.AssessmentType?.Code,
        AssessmentTypeName = a.AssessmentType?.DisplayName,
        AssessmentStatusID = a.AssessmentStatusID,
        AssessmentStatusCode = a.AssessmentStatus?.Code,
        AssessmentStatusName = a.AssessmentStatus?.DisplayName,
        DueDate = a.DueDate,
        TotalMark = a.TotalMark,
        GradeID = a.GradeID,
        GradeLevel = $"{a.Grade?.GradeLevel}",
        SubjectID = a.SubjectID,
        SubjectName = a.Subject?.Description ?? "Unknown Subject",
        CreatedByStaffID = a.CreatedByStaffID,
        CreatedByName = a.CreatedByStaff?.User?.FullName,
        CreatedAt = a.CreatedAt
    };
}