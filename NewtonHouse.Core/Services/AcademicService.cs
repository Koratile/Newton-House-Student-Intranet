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
            // GLOBAL ACCESS: No restrictions
        }
        else if (role == UserRoles.HeadOfDepartment)
        {
            var isHod = await _db.StaffSubjects.AnyAsync(ss =>
                ss.StaffID == staff.StaffID && ss.SubjectID == dto.SubjectID && ss.IsHOD);
            if (!isHod) throw new UnauthorizedAccessException("You are not the HOD of this subject.");
        }
        else if (role == UserRoles.Teacher)
        {
            var isAllocated = await _db.StaffSubjects.AnyAsync(ss =>
                ss.StaffID == staff.StaffID && ss.SubjectID == dto.SubjectID &&
                (ss.GradeID == null || ss.GradeID == dto.GradeID));
            if (!isAllocated) throw new UnauthorizedAccessException("You are not allocated to this subject/grade.");
        }
        else
        {
            throw new UnauthorizedAccessException("Only staff can create assessments.");
        }

        if (dto.DueDate.HasValue && dto.DueDate < dto.AssessmentDate)
            throw new InvalidOperationException("Due date cannot be before the assessment date.");

        var assessment = new Assessment
        {
            AssessmentName = dto.AssessmentName.Trim(),
            AssessmentTypeID = dto.AssessmentTypeID,
            AssessmentStatusID = AssessmentStatusCodes.Draft,
            AssessmentDate = dto.AssessmentDate,
            DueDate = dto.DueDate,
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

    public async Task<bool> UploadMarksAsync(int assessmentId, MarkEntryRequestDto dto, int teacherUserId)
    {
        var assessment = await _db.Assessments.Include(a => a.AssessmentResults).FirstOrDefaultAsync(a => a.AssessmentID == assessmentId)
            ?? throw new InvalidOperationException("Assessment not found.");

        var staff = await _db.Staff.Include(s => s.User).FirstOrDefaultAsync(s => s.UserID == teacherUserId)
            ?? throw new InvalidOperationException("Staff member not found.");

        if (staff.User.UserRole != UserRoles.Admin)
        {
            var isAllocated = await _db.StaffSubjects.AnyAsync(ss =>
                ss.StaffID == staff.StaffID && ss.SubjectID == assessment.SubjectID &&
                (ss.GradeID == null || ss.GradeID == assessment.GradeID));

            if (!isAllocated) throw new UnauthorizedAccessException("You are not allocated to this subject/grade.");
        }

        if (dto.Marks is null || dto.Marks.Count == 0) throw new InvalidOperationException("No marks were provided.");

        var requestedStudentIds = dto.Marks.Select(m => m.StudentID).Distinct().ToList();
        var validStudentIds = await _db.Students
            .Where(s => s.GradeID == assessment.GradeID && requestedStudentIds.Contains(s.StudentID))
            .Select(s => s.StudentID).ToListAsync();

        var invalid = requestedStudentIds.Except(validStudentIds).ToList();
        if (invalid.Count > 0) throw new InvalidOperationException($"Some students are not in this grade: {string.Join(", ", invalid)}");

        foreach (var item in dto.Marks)
        {
            if (item.Mark.HasValue && (item.Mark.Value < 0 || item.Mark.Value > assessment.TotalMarks))
                throw new InvalidOperationException($"Mark for Student {item.StudentID} is out of bounds.");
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
                    existing.RecordedAt = DateTime.UtcNow;
                }
                else
                {
                    _db.AssessmentResults.Add(new AssessmentResult { AssessmentID = assessmentId, StudentID = item.StudentID, Mark = item.Mark, RecordedAt = DateTime.UtcNow });
                }
            }
            assessment.AssessmentStatusID = AssessmentStatusCodes.Marking;
            await _db.SaveChangesAsync();
            await tx.CommitAsync();
        }
        catch { await tx.RollbackAsync(); throw; }
        return true;
    }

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
            if (!isHod) throw new UnauthorizedAccessException("You are not the HOD of this subject.");
        }

        assessment.AssessmentStatusID = AssessmentStatusCodes.Published;
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<List<AssessmentDto>> GetPendingAssessmentsAsync(int staffUserId)
    {
        var staff = await _db.Staff.Include(s => s.User).FirstOrDefaultAsync(s => s.UserID == staffUserId);
        if (staff is null) return [];

        var query = _db.Assessments.AsNoTracking()
            .Include(a => a.Grade).Include(a => a.Subject).Include(a => a.AssessmentType).Include(a => a.AssessmentStatus).Include(a => a.CreatedByStaff).ThenInclude(s => s.User)
            .Where(a => a.AssessmentStatusID == AssessmentStatusCodes.Marking);

        if (staff.User.UserRole == UserRoles.HeadOfDepartment)
        {
            var subjectScope = await _db.StaffSubjects.Where(ss => ss.StaffID == staff.StaffID && ss.IsHOD).Select(ss => ss.SubjectID).ToListAsync();
            query = query.Where(a => subjectScope.Contains(a.SubjectID));
        }

        var assessments = await query.ToListAsync();
        return [.. assessments.Select(MapToDto)];
    }

    public async Task<List<AssessmentDto>> GetTeacherAssessmentsAsync(int teacherUserId)
    {
        var staff = await _db.Staff.Include(s => s.User).FirstOrDefaultAsync(s => s.UserID == teacherUserId);
        if (staff is null) return [];

        var query = _db.Assessments.AsNoTracking()
            .Include(a => a.Grade).Include(a => a.Subject).Include(a => a.AssessmentType).Include(a => a.AssessmentStatus).Include(a => a.CreatedByStaff).ThenInclude(s => s.User);

        if (staff.User.UserRole != UserRoles.Admin)
        {
            var allocations = await _db.StaffSubjects.Where(ss => ss.StaffID == staff.StaffID).Select(ss => new { ss.SubjectID, ss.GradeID }).ToListAsync();
            query = (Microsoft.EntityFrameworkCore.Query.IIncludableQueryable<Assessment, AppUser>)query.Where(a => allocations.Any(alloc => alloc.SubjectID == a.SubjectID && (alloc.GradeID == null || alloc.GradeID == a.GradeID)));
        }

        var assessments = await query.ToListAsync();
        return [.. assessments.Select(MapToDto)];
    }

    private async Task<AssessmentDto> GetAssessmentDtoById(int id)
    {
        var a = await _db.Assessments.AsNoTracking()
            .Include(x => x.Grade).Include(x => x.Subject).Include(x => x.AssessmentType).Include(x => x.AssessmentStatus).Include(x => x.CreatedByStaff).ThenInclude(s => s.User)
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
        AssessmentDate = a.AssessmentDate,
        DueDate = a.DueDate,
        TotalMarks = a.TotalMarks,
        GradeID = a.GradeID,
        GradeName = $"{a.Grade?.GradeLevel} {a.Grade?.ClassSymbol}".Trim(),
        SubjectID = a.SubjectID,
        SubjectName = a.Subject?.Description ?? "Unknown Subject",
        CreatedByStaffID = a.CreatedByStaffID,
        CreatedByName = a.CreatedByStaff?.User?.FullName,
        CreatedAt = a.CreatedAt
    };
}