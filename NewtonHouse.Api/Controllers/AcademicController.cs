#nullable disable
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NewtonHouse.Core.Data;
using NewtonHouse.Core.Dtos.Academic;
using NewtonHouse.Core.Dtos.Common;
using NewtonHouse.Core.Models;

namespace NewtonHouse.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AcademicController(DBContext context) : ControllerBase
{
    private readonly DBContext _context = context;

    // 1. OVERVIEW
    [HttpGet("overview")]
    public async Task<ActionResult<ApiResponse<AcademicOverviewDto>>> GetOverview([FromQuery] int? studentId)
    {
        var id = await ResolveStudentIdAsync(studentId);
        if (id is null) return Forbid();

        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        // OPTIMIZATION: Project directly to what we need, no need to Include(s => s.User)
        var student = await _context.Students
            .AsNoTracking()
            .Where(s => s.StudentID == id)
            .Select(s => new { s.GradeID })
            .FirstOrDefaultAsync();

        if (student == null) return NotFound();

        var upcoming = await _context.Assessments
            .AsNoTracking()
            .Where(a => a.GradeID == student.GradeID && a.DueDate >= today && a.AssessmentStatusID == 1)
            .OrderBy(a => a.DueDate).Take(5)
            .Select(a => new AssessmentItemDto
            {
                AssessmentID = a.AssessmentID,
                AssessmentName = a.AssessmentName,
                SubjectName = a.Subject.Description,
                DueDate = a.DueDate,
                TotalMarks = a.TotalMarks,
                TypeCode = a.AssessmentType.Code
            }).ToListAsync();

        var dto = new AcademicOverviewDto
        {
            OverallAverage = await _context.AssessmentResults
                .AsNoTracking()
                .Where(r => r.StudentID == id && r.Mark != null)
                .AverageAsync(r => (decimal?)r.Mark) ?? 0,
            SubjectCount = await _context.StudentSubjects
                .AsNoTracking()
                .CountAsync(ss => ss.StudentID == id),
            UpcomingAssessmentCount = upcoming.Count,
            UpcomingAssessments = upcoming
        };

        return Ok(ApiResponse<AcademicOverviewDto>.Ok(dto));
    }

    // 2. SUBJECTS (OPTIMIZED: Removed N+1 sub-query)
    [HttpGet("student/{studentId:int}/subjects")]
    public async Task<ActionResult<ApiResponse<IEnumerable<SubjectSummaryDto>>>> GetSubjects(int studentId)
    {
        if (!await CanAccessStudentAsync(studentId)) return Forbid();

        var subjects = await _context.StudentSubjects
            .AsNoTracking()
            .Where(ss => ss.StudentID == studentId)
            .Select(ss => new SubjectSummaryDto
            {
                SubjectID = ss.SubjectID,
                SubjectName = ss.Subject.Description,
                Description = ss.Subject.SubjectType,
                // OPTIMIZATION: Use navigation properties instead of hitting the DB again
                TeacherName = _context.StaffSubjects
                    .Where(st => st.SubjectID == ss.SubjectID && st.GradeID == ss.Student.GradeID)
                    .Select(st => st.Staff.User.FullName)
                    .FirstOrDefault() ?? "Unassigned",
                CurrentMark = _context.AssessmentResults
                    .AsNoTracking()
                    .Where(r => r.StudentID == studentId && r.Assessment.SubjectID == ss.SubjectID && r.Mark != null)
                    .Average(r => (double?)r.Mark) ?? 0
            }).ToListAsync();

        return Ok(ApiResponse<IEnumerable<SubjectSummaryDto>>.Ok(subjects));
    }

    // 3. MARKS
    [HttpGet("student/{studentId:int}/marks")]
    public async Task<ActionResult<ApiResponse<IEnumerable<MarkRecordDto>>>> GetMarks(int studentId)
    {
        if (!await CanAccessStudentAsync(studentId)) return Forbid();

        var marks = await _context.AssessmentResults
            .AsNoTracking() // ADDED
            .Where(r => r.StudentID == studentId && r.Mark != null)
            .OrderByDescending(r => r.Assessment.AssessmentDate)
            .Select(r => new MarkRecordDto
            {
                ResultID = r.ResultID,
                Subject = r.Assessment.Subject.Description,
                AssessmentName = r.Assessment.AssessmentName,
                AssessmentType = r.Assessment.AssessmentType.Code,
                MarkObtained = r.Mark.Value,
                TotalMarks = r.Assessment.TotalMarks,
                DateRecorded = r.RecordedAt
            }).ToListAsync();

        return Ok(ApiResponse<IEnumerable<MarkRecordDto>>.Ok(marks));
    }

    // 4. TEACHERS
    [HttpGet("student/{studentId:int}/teachers")]
    public async Task<ActionResult<ApiResponse<IEnumerable<TeacherSummaryDto>>>> GetTeachers(int studentId)
    {
        if (!await CanAccessStudentAsync(studentId)) return Forbid();

        var teachers = await _context.StaffSubjects
            .AsNoTracking() // ADDED
            .Where(ss => _context.StudentSubjects.Any(s => s.StudentID == studentId && s.SubjectID == ss.SubjectID))
            .Select(ss => new TeacherSummaryDto
            {
                StaffID = ss.StaffID,
                FullName = ss.Staff.User.FullName,
                Subject = ss.Subject.Description,
                Email = ss.Staff.User.Email,
                Phone = ss.Staff.ContactNumber
            }).Distinct().ToListAsync();

        return Ok(ApiResponse<IEnumerable<TeacherSummaryDto>>.Ok(teachers));
    }

    // 5. ASSESSMENTS
    [HttpGet("student/{studentId:int}/assessments")]
    public async Task<ActionResult<ApiResponse<IEnumerable<AssessmentItemDto>>>> GetAssessments(int studentId)
    {
        if (!await CanAccessStudentAsync(studentId)) return Forbid();

        var gradeId = await _context.Students
            .AsNoTracking()
            .Where(s => s.StudentID == studentId)
            .Select(s => s.GradeID).FirstOrDefaultAsync();

        var assessments = await _context.Assessments
            .AsNoTracking() // ADDED
            .Where(a => a.GradeID == gradeId && a.AssessmentStatusID == 1)
            .OrderBy(a => a.DueDate)
            .Select(a => new AssessmentItemDto
            {
                AssessmentID = a.AssessmentID,
                AssessmentName = a.AssessmentName,
                SubjectName = a.Subject.Description,
                DueDate = a.DueDate,
                TotalMarks = a.TotalMarks,
                TypeCode = a.AssessmentType.Code
            }).ToListAsync();

        return Ok(ApiResponse<IEnumerable<AssessmentItemDto>>.Ok(assessments));
    }

    // 6. TRENDS
    [HttpGet("student/{studentId:int}/trends")]
    public async Task<ActionResult<ApiResponse<IEnumerable<AcademicTrendPointDto>>>> GetTrends(int studentId)
    {
        if (!await CanAccessStudentAsync(studentId)) return Forbid();

        var results = await _context.AssessmentResults
            .AsNoTracking() // ADDED
            .Where(r => r.StudentID == studentId && r.Mark != null)
            .Select(r => new {
                Term = GetTermFromDate(r.Assessment.AssessmentDate),
                Mark = r.Mark.Value,
                Total = r.Assessment.TotalMarks
            }).ToListAsync();

        var trend = results.GroupBy(x => x.Term).Select(g => new AcademicTrendPointDto
        {
            Term = g.Key,
            OverallAverage = g.Sum(x => x.Mark) / g.Sum(x => x.Total) * 100
        }).ToList();

        foreach (var t in TermPeriods.All)
        {
            if (!trend.Any(x => x.Term == t)) trend.Add(new AcademicTrendPointDto { Term = t, OverallAverage = 0 });
        }
        trend = [.. trend.OrderBy(t => t.Term)];

        return Ok(ApiResponse<IEnumerable<AcademicTrendPointDto>>.Ok(trend));
    }

    // 7. REPORT CARDS
    [HttpGet("student/{studentId:int}/report-cards")]
    public async Task<ActionResult<ApiResponse<IEnumerable<ReportCardSummaryDto>>>> GetReportCards(int studentId)
    {
        if (!await CanAccessStudentAsync(studentId)) return Forbid();

        // Views are already optimized, but AsNoTracking is good practice
        var cards = await _context.vw_ReportCardSummaries
            .AsNoTracking()
            .Where(r => r.StudentID == studentId)
            .OrderByDescending(r => r.AcademicYear).ThenByDescending(r => r.Term)
            .Select(r => new ReportCardSummaryDto
            {
                ReportCardID = r.ReportCardID,
                StudentID = r.StudentID,
                Term = r.Term,
                AcademicYear = r.AcademicYear,
                GradeName = r.GradeName,
                OverallAverage = r.OverallAverage,
                StatusCode = r.StatusCode,
                PublishedAt = r.PublishedAt
            }).ToListAsync();

        return Ok(ApiResponse<IEnumerable<ReportCardSummaryDto>>.Ok(cards));
    }

    // 8. COMMENTS
    [HttpGet("student/{studentId:int}/comments")]
    public async Task<ActionResult<ApiResponse<IEnumerable<TeacherCommentSummaryDto>>>> GetComments(int studentId)
    {
        if (!await CanAccessStudentAsync(studentId)) return Forbid();

        var comments = await _context.TeacherComments
            .AsNoTracking() // ADDED
            .Where(c => c.StudentID == studentId)
            .OrderByDescending(c => c.CommentDate)
            .Select(c => new TeacherCommentSummaryDto
            {
                CommentID = c.CommentID,
                CommentText = c.CommentText,
                CommentDate = c.CommentDate,
                StaffName = c.Staff.User.FullName
            }).ToListAsync();

        return Ok(ApiResponse<IEnumerable<TeacherCommentSummaryDto>>.Ok(comments));
    }

    // 9. LEARNING SUPPORT (Wellness)
    [HttpGet("student/{studentId:int}/support")]
    public async Task<ActionResult<ApiResponse<IEnumerable<LearningSupportUpdateDto>>>> GetSupport(int studentId)
    {
        if (!await CanAccessStudentAsync(studentId)) return Forbid();

        var notes = await _context.SupportNotes
            .AsNoTracking() // ADDED
            .Where(n => n.StudentID == studentId)
            .OrderByDescending(n => n.CreatedAt)
            .Select(n => new LearningSupportUpdateDto
            {
                UpdateID = n.SupportNoteID,
                StudentID = n.StudentID,
                Title = n.Category != null ? n.Category.DisplayName : "Support Note",
                CategoryID = n.CategoryID ?? 0,
                Update = n.NoteText,
                SupportStaff = n.AuthorStaff.User.FullName,
                DatePosted = n.CreatedAt
            }).ToListAsync();

        return Ok(ApiResponse<IEnumerable<LearningSupportUpdateDto>>.Ok(notes));
    }

    // --- HELPERS ---
    private async Task<int?> ResolveStudentIdAsync(int? requested)
    {
        if (User.IsInRole("Admin") || User.IsInRole("Teacher")) return requested;
        var userIdStr = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (!int.TryParse(userIdStr, out var userId)) return null;

        if (User.IsInRole("Student"))
            return await _context.Students.AsNoTracking().Where(s => s.UserID == userId).Select(s => (int?)s.StudentID).FirstOrDefaultAsync();

        if (User.IsInRole("Parent") && requested.HasValue)
            return requested;

        return null;
    }

    private async Task<bool> CanAccessStudentAsync(int studentId)
    {
        if (User.IsInRole("Admin") || User.IsInRole("Teacher")) return true;
        var userIdStr = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (!int.TryParse(userIdStr, out var userId)) return false;

        if (User.IsInRole("Student"))
            return await _context.Students.AsNoTracking().AnyAsync(s => s.StudentID == studentId && s.UserID == userId);

        if (User.IsInRole("Parent"))
            return await _context.Students.AsNoTracking().AnyAsync(s => s.StudentID == studentId && s.Parents.Any(p => p.User.UserID == userId));

        return false;
    }

    private static string GetTermFromDate(DateOnly date) => date.Month switch
    {
        >= 1 and <= 3 => TermPeriods.Term1,
        >= 4 and <= 6 => TermPeriods.Term2,
        >= 7 and <= 9 => TermPeriods.Term3,
        _ => TermPeriods.Term4
    };
}