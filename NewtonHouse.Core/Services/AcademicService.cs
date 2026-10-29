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
    Task<List<AssessmentDto>> GetPendingAssessmentsAsync();
    Task<List<AssessmentDto>> GetTeacherAssessmentsAsync(int teacherUserId);
}

public class AcademicsService(DBContext db) : IAcademicsService
{
    private readonly DBContext _db = db;

    public async Task<AssessmentDto> CreateAssignmentAsync(CreateAssessmentDto dto, int staffUserId)
    {
        var staff = await _db.Staff.FirstOrDefaultAsync(s => s.UserID == staffUserId)
            ?? throw new InvalidOperationException("Staff member not found.");

        if (!await _db.Grades.AnyAsync(g => g.GradeID == dto.GradeID))
            throw new InvalidOperationException($"Grade {dto.GradeID} does not exist.");

        if (!await _db.Subjects.AnyAsync(s => s.SubjectID == dto.SubjectID))
            throw new InvalidOperationException($"Subject {dto.SubjectID} does not exist.");

        if (dto.DueDate.HasValue && dto.DueDate < dto.AssessmentDate)
            throw new InvalidOperationException("Due date cannot be before the assessment date.");

        var assessment = new Assessment
        {
            AssessmentName = dto.AssessmentName.Trim(),
            AssessmentTypeID = dto.AssessmentTypeID,
            AssessmentStatusID = AssessmentStatusCodes.Draft,
            AssessmentDate = dto.AssessmentDate,
            DueDate = (DateTime)dto.DueDate,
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
        var assessment = await _db.Assessments
            .Include(a => a.AssessmentResults)
            .Include(a => a.Subject)
            .FirstOrDefaultAsync(a => a.AssessmentID == assessmentId)
            ?? throw new InvalidOperationException("Assessment not found.");

        var staff = await _db.Staff.FirstOrDefaultAsync(s => s.UserID == teacherUserId)
            ?? throw new InvalidOperationException("Teacher not found.");

        // Teacher must be allocated to this subject in this grade (or in all grades)
        var isAllocated = await _db.StaffSubjects.AnyAsync(ss =>
            ss.StaffID == staff.StaffID &&
            ss.SubjectID == assessment.SubjectID &&
            (ss.GradeID == null || ss.GradeID == assessment.GradeID));

        if (!isAllocated)
            throw new InvalidOperationException("Unauthorized: You are not allocated to this subject/grade.");

        if (dto.Marks is null || dto.Marks.Count == 0)
            throw new InvalidOperationException("No marks were provided.");

        // Validate all marks first — nothing is written if any fails
        foreach (var item in dto.Marks)
        {
            if (item.Mark < 0)
                throw new InvalidOperationException($"Mark for Student {item.StudentID} cannot be negative.");

            if (item.Mark > assessment.TotalMarks)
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

    public async Task<bool> ApproveMarksAsync(int assessmentId, int staffUserId)
    {
        var staff = await _db.Staff.FirstOrDefaultAsync(s => s.UserID == staffUserId)
            ?? throw new InvalidOperationException("Staff member not found.");

        if (staff.JobRole is not ("HeadOfDepartment" or "Principal" or "VicePrincipal" or "Administrator"))
            throw new InvalidOperationException("Only HOD, Principal or Administrator can approve marks.");

        var assessment = await _db.Assessments.FindAsync(assessmentId)
            ?? throw new InvalidOperationException("Assessment not found.");

        if (assessment.AssessmentStatusID != AssessmentStatusCodes.Marking)
            throw new InvalidOperationException("Only assessments in 'Marking' status can be approved.");

        assessment.AssessmentStatusID = AssessmentStatusCodes.Published;
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<List<AssessmentDto>> GetPendingAssessmentsAsync()
    {
        var assessments = await _db.Assessments
            .AsNoTracking()
            .Include(a => a.Grade)
            .Include(a => a.Subject)
            .Include(a => a.AssessmentType)
            .Include(a => a.AssessmentStatus)
            .Include(a => a.CreatedByStaff).ThenInclude(s => s.User)
            .Where(a => a.AssessmentStatusID == AssessmentStatusCodes.Marking)
            .ToListAsync();

        return [.. assessments.Select(MapToDto)];
    }

    public async Task<List<AssessmentDto>> GetTeacherAssessmentsAsync(int teacherUserId)
    {
        var staff = await _db.Staff.FirstOrDefaultAsync(s => s.UserID == teacherUserId);
        if (staff is null) return [];

        var subjectIds = await _db.StaffSubjects
            .Where(ss => ss.StaffID == staff.StaffID)
            .Select(ss => ss.SubjectID)
            .ToListAsync();

        var assessments = await _db.Assessments
            .AsNoTracking()
            .Include(a => a.Grade)
            .Include(a => a.Subject)
            .Include(a => a.AssessmentType)
            .Include(a => a.AssessmentStatus)
            .Include(a => a.CreatedByStaff).ThenInclude(s => s.User)
            .Where(a => subjectIds.Contains(a.SubjectID))
            .ToListAsync();

        return [.. assessments.Select(MapToDto)];
    }

    private async Task<AssessmentDto> GetAssessmentDtoById(int id)
    {
        var a = await _db.Assessments
            .AsNoTracking()
            .Include(x => x.Grade)
            .Include(x => x.Subject)
            .Include(x => x.AssessmentType)
            .Include(x => x.AssessmentStatus)
            .Include(x => x.CreatedByStaff).ThenInclude(s => s.User)
            .FirstAsync(x => x.AssessmentID == id);

        return MapToDto(a);
    }

    private static AssessmentDto MapToDto(Assessment a) => new()
    {
        AssessmentID = a.AssessmentID,
        AssessmentName = a.AssessmentName,
        AssessmentTypeName = a.AssessmentType?.DisplayName,
        AssessmentStatusName = a.AssessmentStatus?.DisplayName,
        AssessmentDate = DateOnly.FromDateTime(a.AssessmentDate),
        DueDate = a.DueDate,
        TotalMarks = a.TotalMarks,
        GradeName = $"{a.Grade?.GradeLevel} {a.Grade?.ClassSymbol}",
        SubjectName = a.Subject?.Description ?? "Unknown Subject",
        CreatedByName = a.CreatedByStaff?.User?.FullName
    };
}