#nullable disable
using Microsoft.EntityFrameworkCore;
using NewtonHouse.Core.Data;
using NewtonHouse.Core.Dtos.Academic;
using NewtonHouse.Core.Models;
using NewtonHouse.Core.Services;

namespace NewtonHouse.Api.Services;

public interface IAcademicsService
{
    // 1. Create Assignment (Head of Academics / Admin)
    Task<AssessmentDto> CreateAssignmentAsync(CreateAssessmentDto dto, int staffUserId);

    // 2. Upload Marks (Teacher)
    Task<bool> UploadMarksAsync(int assessmentId, MarkEntryRequestDto dto, int teacherUserId);

    // 3. Approve Marks (Head of Academics)
    Task<bool> ApproveMarksAsync(int assessmentId);

    // 4. Get pending assessments (Head of Academics Dashboard)
    Task<List<AssessmentDto>> GetPendingAssessmentsAsync();

    // 5. Get assessments for a specific teacher (Teacher Dashboard)
    Task<List<AssessmentDto>> GetTeacherAssessmentsAsync(int teacherUserId);
}

public class AcademicsService : IAcademicsService
{
    private readonly DBContext _db;

    public AcademicsService(DBContext db)
    {
        _db = db;
    }

    public async Task<AssessmentDto> CreateAssignmentAsync(CreateAssessmentDto dto, int staffUserId)
    {
        var staff = await _db.Staff.FirstOrDefaultAsync(s => s.UserID == staffUserId);
        if (staff == null) throw new Exception("Staff member not found.");

        var assessment = new Assessment
        {
            AssessmentName = dto.AssessmentName,
            AssessmentTypeID = dto.AssessmentTypeID,
            AssessmentStatusID = AssessmentStatusCodes.Draft, // Uses the constant!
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
        var assessment = await _db.Assessments
            .Include(a => a.AssessmentResults)
            .Include(a => a.Subject) // Ensure Subject is loaded for validation
            .FirstOrDefaultAsync(a => a.AssessmentID == assessmentId);

        if (assessment == null) throw new Exception("Assessment not found.");

        var staff = await _db.Staff.FirstOrDefaultAsync(s => s.UserID == teacherUserId);
        if (staff == null) throw new Exception("Teacher not found.");

        // Ensure teacher is allocated
        var isAllocated = await _db.StaffSubjects.AnyAsync(ss =>
            ss.StaffID == staff.StaffID &&
            ss.SubjectID == assessment.SubjectID);

        if (!isAllocated) throw new Exception("Unauthorized: You are not allocated to this subject.");

        foreach (var item in dto.Marks)
        {
            if (item.Mark > assessment.TotalMarks)
                throw new Exception($"Mark for Student {item.StudentID} exceeds Total Marks ({assessment.TotalMarks}).");

            var existingResult = assessment.AssessmentResults.FirstOrDefault(r => r.StudentID == item.StudentID);

            if (existingResult != null)
            {
                existingResult.Mark = item.Mark;
                existingResult.RecordedAt = DateTime.UtcNow;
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

        // Set to Marking status (waiting for HOA approval)
        assessment.AssessmentStatusID = AssessmentStatusCodes.Marking;
        await _db.SaveChangesAsync();

        return true;
    }

    public async Task<bool> ApproveMarksAsync(int assessmentId)
    {
        var assessment = await _db.Assessments.FindAsync(assessmentId);
        if (assessment == null) throw new Exception("Assessment not found.");

        // Set to Published (visible to parents)
        assessment.AssessmentStatusID = AssessmentStatusCodes.Published;
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<List<AssessmentDto>> GetPendingAssessmentsAsync()
    {
        var assessments = await _db.Assessments
            .AsNoTracking()
            .Include(a => a.Grade)
            .Include(a => a.Subject) // REQUIRED FOR UI
            .Include(a => a.AssessmentType)
            .Include(a => a.AssessmentStatus)
            .Include(a => a.CreatedByStaff).ThenInclude(s => s.User)
            .Where(a => a.AssessmentStatusID == AssessmentStatusCodes.Marking) // Only show 'Marking' status
            .ToListAsync();

        return assessments.Select(MapToDto).ToList();
    }

    public async Task<List<AssessmentDto>> GetTeacherAssessmentsAsync(int teacherUserId)
    {
        var staff = await _db.Staff.FirstOrDefaultAsync(s => s.UserID == teacherUserId);
        if (staff == null) return new List<AssessmentDto>();

        var subjectIds = await _db.StaffSubjects
            .Where(ss => ss.StaffID == staff.StaffID)
            .Select(ss => ss.SubjectID)
            .ToListAsync();

        var assessments = await _db.Assessments
            .AsNoTracking()
            .Include(a => a.Grade)
            .Include(a => a.Subject) // REQUIRED FOR UI
            .Include(a => a.AssessmentType)
            .Include(a => a.AssessmentStatus)
            .Include(a => a.CreatedByStaff).ThenInclude(s => s.User)
            .Where(a => subjectIds.Contains(a.SubjectID))
            .ToListAsync();

        return assessments.Select(MapToDto).ToList();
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

    private AssessmentDto MapToDto(Assessment a)
    {
        return new AssessmentDto
        {
            AssessmentID = a.AssessmentID,
            AssessmentName = a.AssessmentName,
            AssessmentTypeName = a.AssessmentType?.DisplayName,
            AssessmentStatusName = a.AssessmentStatus?.DisplayName,
            AssessmentDate = a.AssessmentDate,
            DueDate = a.DueDate,
            TotalMarks = a.TotalMarks,
            GradeName = $"{a.Grade?.GradeLevel} {a.Grade?.ClassSymbol}",
            SubjectName = a.Subject?.Description ?? "Unknown Subject", // FIX: Ensures UI displays subject
            CreatedByName = a.CreatedByStaff?.User?.FullName
        };
    }
}