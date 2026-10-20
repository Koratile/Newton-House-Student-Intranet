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
public class AcademicController : ControllerBase
{
    private readonly DBContext _context;

    public AcademicController(DBContext context)
    {
        _context = context;
    }

    // ------------------------------------------------------------
    // GET /api/academic/overview?studentId=5
    // ------------------------------------------------------------
    [HttpGet("overview")]
    public async Task<ActionResult<ApiResponse<AcademicOverviewDto>>> GetOverview([FromQuery] int? studentId = null)
    {
        var effectiveStudentId = await ResolveStudentScopeAsync(studentId);
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        // Subject count
        var subjectCount = await _context.Subjects.CountAsync();

        // Upcoming assessments
        var upcomingQuery = _context.Assessments
            .AsNoTracking()
            .Where(a => a.DueDate >= today
                     && a.AssessmentStatusID == AssessmentStatusCodes.Published);

        if (effectiveStudentId.HasValue)
        {
            var gradeId = await _context.Students
                .Where(s => s.StudentID == effectiveStudentId.Value)
                .Select(s => (int?)s.GradeID)
                .FirstOrDefaultAsync();

            if (gradeId.HasValue)
                upcomingQuery = upcomingQuery.Where(a => a.GradeID == gradeId.Value);
        }

        var upcoming = await upcomingQuery
            .OrderBy(a => a.DueDate)
            .Take(5)
            .Select(a => new AssessmentItemDto
            {
                AssessmentID = a.AssessmentID,
                AssessmentName = a.AssessmentName,
                SubjectName = a.Subject.Description,
                DueDate = a.DueDate,
                TotalMarks = a.TotalMarks,
                TypeCode = a.AssessmentType.Code
            })
            .ToListAsync();

        // Overall average
        decimal? overallAverage = null;
        if (effectiveStudentId.HasValue)
            overallAverage = await ComputeAverageAsync(effectiveStudentId.Value);

        // Trend
        var trend = new List<AcademicTrendPointDto>();
        if (effectiveStudentId.HasValue)
        {
            var results = await _context.AssessmentResults
                .AsNoTracking()
                .Where(r => r.StudentID == effectiveStudentId.Value
                         && r.Mark != null
                         && r.Assessment.AssessmentStatusID == AssessmentStatusCodes.Published)
                .Select(r => new
                {
                    Term = GetTermFromDate(r.Assessment.AssessmentDate),
                    Mark = r.Mark.Value,
                    Total = r.Assessment.TotalMarks
                })
                .ToListAsync();

            trend = results
                .GroupBy(x => x.Term)
                .Select(g => new AcademicTrendPointDto
                {
                    Term = g.Key,
                    OverallAverage = g.Sum(x => x.Mark) / g.Sum(x => x.Total) * 100
                })
                .ToList();
        }

        foreach (var termName in TermPeriods.All)
        {
            if (!trend.Any(t => t.Term == termName))
                trend.Add(new AcademicTrendPointDto { Term = termName, OverallAverage = 0 });
        }
        trend = trend.OrderBy(t => t.Term).ToList();

        // Latest report card
        ReportCardSummaryDto latestReportCard = null;
        if (effectiveStudentId.HasValue)
        {
            latestReportCard = await _context.vw_ReportCardSummaries
                .AsNoTracking()
                .Where(r => r.StudentID == effectiveStudentId.Value
                         && r.StatusCode == ReportCardStatuses.Published)
                .OrderByDescending(r => r.AcademicYear)
                .ThenByDescending(r => r.Term)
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
                })
                .FirstOrDefaultAsync();
        }

        // Latest comment
        TeacherCommentSummaryDto latestComment = null;
        if (effectiveStudentId.HasValue)
        {
            latestComment = await _context.TeacherComments
                .AsNoTracking()
                .Where(c => c.StudentID == effectiveStudentId.Value)
                .OrderByDescending(c => c.CommentDate)
                .Select(c => new TeacherCommentSummaryDto
                {
                    CommentID = c.CommentID,
                    CommentText = c.CommentText,
                    CommentDate = c.CommentDate,
                    StaffName = c.Staff.User.FullName
                })
                .FirstOrDefaultAsync();
        }

        // Latest support note
        LearningSupportUpdateDto latestSupport = null;
        if (effectiveStudentId.HasValue)
        {
            var note = await _context.SupportNotes
                .AsNoTracking()
                .Where(n => n.StudentID == effectiveStudentId.Value)
                .Where(n => n.Visibility != SupportNoteVisibilities.Private
                         || User.IsInRole(UserRoles.Admin)
                         || User.IsInRole(UserRoles.HeadOfDepartment))
                .OrderByDescending(n => n.CreatedAt)
                .Select(n => new
                {
                    n.SupportNoteID,
                    n.StudentID,
                    n.CategoryID,
                    CategoryName = n.Category != null ? n.Category.DisplayName : null,
                    n.NoteText,
                    n.CreatedAt,
                    StaffName = n.AuthorStaff.User.FullName
                })
                .FirstOrDefaultAsync();

            if (note != null)
            {
                latestSupport = new LearningSupportUpdateDto
                {
                    UpdateID = note.SupportNoteID,
                    StudentID = note.StudentID,
                    Title = note.CategoryName ?? "Support note",
                    CategoryID = note.CategoryID ?? 0,
                    CategoryName = note.CategoryName,
                    Update = note.NoteText,
                    NextSteps = null,
                    SupportStaff = note.StaffName,
                    DatePosted = note.CreatedAt
                };
            }
        }

        var dto = new AcademicOverviewDto
        {
            OverallAverage = overallAverage,
            SubjectCount = subjectCount,
            UpcomingAssessmentCount = upcoming.Count,
            Trend = trend,
            UpcomingAssessments = upcoming,
            LatestReportCard = latestReportCard,
            LatestComment = latestComment,
            LatestSupportUpdate = latestSupport
        };

        return Ok(ApiResponse<AcademicOverviewDto>.Ok(dto));
    }

    // ------------------------------------------------------------
    // GET /api/academic/student/{id}/performance
    // ------------------------------------------------------------
    [HttpGet("student/{studentId:int}/performance")]
    public async Task<ActionResult<ApiResponse<StudentPerformanceDto>>> GetStudentPerformance(int studentId)
    {
        if (!await CanAccessStudentAsync(studentId))
            return Forbid();

        var student = await _context.Students
            .AsNoTracking()
            .Include(s => s.User)
            .Include(s => s.Grade)
            .FirstOrDefaultAsync(s => s.StudentID == studentId);

        if (student is null)
            return NotFound(ApiResponse<StudentPerformanceDto>.NotFound($"Student {studentId} not found."));

        var subjectRows = await _context.AssessmentResults
            .AsNoTracking()
            .Where(r => r.StudentID == studentId
                     && r.Mark != null
                     && r.Assessment.AssessmentStatusID == AssessmentStatusCodes.Published)
            .GroupBy(r => new { r.Assessment.SubjectID, r.Assessment.Subject.Description })
            .Select(g => new SubjectPerformanceDto
            {
                SubjectID = g.Key.SubjectID,
                SubjectName = g.Key.Description,
                AssessmentCount = g.Count(),
                AveragePercentage = g.Sum(x => x.Mark.Value) / g.Sum(x => x.Assessment.TotalMarks) * 100,
                BestPercentage = g.Max(x => x.Mark.Value / x.Assessment.TotalMarks * 100),
                WeakestPercentage = g.Min(x => x.Mark.Value / x.Assessment.TotalMarks * 100)
            })
            .OrderByDescending(x => x.AveragePercentage)
            .ToListAsync();

        var dto = new StudentPerformanceDto
        {
            StudentID = student.StudentID,
            StudentName = student.User.FullName,
            GradeName = student.Grade != null
                ? $"{student.Grade.GradeLevel} {student.Grade.ClassSymbol}"
                : null,
            OverallAverage = subjectRows.Any() ? subjectRows.Average(x => x.AveragePercentage) : null,
            Subjects = subjectRows
        };

        return Ok(ApiResponse<StudentPerformanceDto>.Ok(dto));
    }

    // ------------------------------------------------------------
    // GET /api/academic/student/{id}/report-cards
    // ------------------------------------------------------------
    [HttpGet("student/{studentId:int}/report-cards")]
    public async Task<ActionResult<ApiResponse<IEnumerable<ReportCardSummaryDto>>>> GetReportCards(int studentId)
    {
        if (!await CanAccessStudentAsync(studentId))
            return Forbid();

        if (!await _context.Students.AnyAsync(s => s.StudentID == studentId))
            return NotFound(ApiResponse<IEnumerable<ReportCardSummaryDto>>.NotFound($"Student {studentId} not found."));

        var cards = await _context.vw_ReportCardSummaries
            .AsNoTracking()
            .Where(r => r.StudentID == studentId)
            .OrderByDescending(r => r.AcademicYear)
            .ThenByDescending(r => r.Term)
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
            })
            .ToListAsync();

        return Ok(ApiResponse<IEnumerable<ReportCardSummaryDto>>.Ok(cards));
    }

    // ------------------------------------------------------------
    // GET /api/academic/student/{id}/marks
    // ------------------------------------------------------------
    [HttpGet("student/{studentId:int}/marks")]
    public async Task<ActionResult<ApiResponse<IEnumerable<MarkRecordDto>>>> GetMarks(int studentId)
    {
        if (!await CanAccessStudentAsync(studentId))
            return Forbid();

        var marks = await _context.AssessmentResults
            .AsNoTracking()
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
            })
            .ToListAsync();

        return Ok(ApiResponse<IEnumerable<MarkRecordDto>>.Ok(marks));
    }

    // ------------------------------------------------------------
    // GET /api/academic/student/{id}/subjects
    // ------------------------------------------------------------
    [HttpGet("student/{studentId:int}/subjects")]
    public async Task<ActionResult<ApiResponse<IEnumerable<SubjectSummaryDto>>>> GetSubjects(int studentId)
    {
        if (!await CanAccessStudentAsync(studentId))
            return Forbid();

        var subjects = await _context.StudentSubjects
            .AsNoTracking()
            .Where(ss => ss.StudentID == studentId)
            .Select(ss => new SubjectSummaryDto
            {
                SubjectID = ss.SubjectID,
                SubjectName = ss.Subject.Description,
                Description = ss.Subject.SubjectType,
                TeacherName = _context.StaffSubjects
                    .Where(st => st.SubjectID == ss.SubjectID
                              && st.GradeID == null)
                    .Select(st => st.Staff.User.FullName)
                    .FirstOrDefault(),
                CurrentMark = _context.AssessmentResults
                    .Where(r => r.StudentID == studentId
                             && r.Assessment.SubjectID == ss.SubjectID
                             && r.Mark != null)
                    .Average(r => (double?)r.Mark.Value) ?? 0
            })
            .ToListAsync();

        return Ok(ApiResponse<IEnumerable<SubjectSummaryDto>>.Ok(subjects));
    }

    // ------------------------------------------------------------
    // GET /api/academic/student/{id}/comments
    // ------------------------------------------------------------
    [HttpGet("student/{studentId:int}/comments")]
    public async Task<ActionResult<ApiResponse<IEnumerable<TeacherCommentSummaryDto>>>> GetComments(int studentId)
    {
        if (!await CanAccessStudentAsync(studentId))
            return Forbid();

        var comments = await _context.TeacherComments
            .AsNoTracking()
            .Where(c => c.StudentID == studentId)
            .OrderByDescending(c => c.CommentDate)
            .Select(c => new TeacherCommentSummaryDto
            {
                CommentID = c.CommentID,
                CommentText = c.CommentText,
                CommentDate = c.CommentDate,
                StaffName = c.Staff.User.FullName
            })
            .ToListAsync();

        return Ok(ApiResponse<IEnumerable<TeacherCommentSummaryDto>>.Ok(comments));
    }

    // ------------------------------------------------------------
    // GET /api/academic/student/{id}/assessments
    // ------------------------------------------------------------
    [HttpGet("student/{studentId:int}/assessments")]
    public async Task<ActionResult<ApiResponse<IEnumerable<AssessmentItemDto>>>> GetAssessments(int studentId)
    {
        if (!await CanAccessStudentAsync(studentId))
            return Forbid();

        var gradeId = await _context.Students
            .Where(s => s.StudentID == studentId)
            .Select(s => s.GradeID)
            .FirstOrDefaultAsync();

        if (gradeId == 0)
            return NotFound(ApiResponse<IEnumerable<AssessmentItemDto>>.NotFound($"Student {studentId} not found."));

        var assessments = await _context.Assessments
            .AsNoTracking()
            .Where(a => a.GradeID == gradeId
                     && a.AssessmentStatusID == AssessmentStatusCodes.Published)
            .OrderBy(a => a.DueDate)
            .Select(a => new AssessmentItemDto
            {
                AssessmentID = a.AssessmentID,
                AssessmentName = a.AssessmentName,
                SubjectName = a.Subject.Description,
                DueDate = a.DueDate,
                TotalMarks = a.TotalMarks,
                TypeCode = a.AssessmentType.Code
            })
            .ToListAsync();

        return Ok(ApiResponse<IEnumerable<AssessmentItemDto>>.Ok(assessments));
    }

    // ------------------------------------------------------------
    // GET /api/academic/student/{id}/trends
    // ------------------------------------------------------------
    [HttpGet("student/{studentId:int}/trends")]
    public async Task<ActionResult<ApiResponse<IEnumerable<AcademicTrendPointDto>>>> GetTrends(int studentId)
    {
        if (!await CanAccessStudentAsync(studentId))
            return Forbid();

        var results = await _context.AssessmentResults
            .AsNoTracking()
            .Where(r => r.StudentID == studentId
                     && r.Mark != null
                     && r.Assessment.AssessmentStatusID == AssessmentStatusCodes.Published)
            .Select(r => new
            {
                Term = GetTermFromDate(r.Assessment.AssessmentDate),
                Mark = r.Mark.Value,
                Total = r.Assessment.TotalMarks
            })
            .ToListAsync();

        var trend = results
            .GroupBy(x => x.Term)
            .Select(g => new AcademicTrendPointDto
            {
                Term = g.Key,
                OverallAverage = g.Sum(x => x.Mark) / g.Sum(x => x.Total) * 100
            })
            .ToList();

        foreach (var termName in TermPeriods.All)
        {
            if (!trend.Any(t => t.Term == termName))
                trend.Add(new AcademicTrendPointDto { Term = termName, OverallAverage = 0 });
        }
        trend = trend.OrderBy(t => t.Term).ToList();

        return Ok(ApiResponse<IEnumerable<AcademicTrendPointDto>>.Ok(trend));
    }

    // ------------------------------------------------------------
    // GET /api/academic/subjects
    // ------------------------------------------------------------
    [HttpGet("subjects")]
    public async Task<ActionResult<ApiResponse<IEnumerable<SubjectDto>>>> GetSubjectsList()
    {
        var list = await _context.Subjects
            .AsNoTracking()
            .OrderBy(s => s.Description)
            .Select(s => new SubjectDto
            {
                SubjectID = s.SubjectID,
                Description = s.Description,
                SubjectType = s.SubjectType
            })
            .ToListAsync();

        return Ok(ApiResponse<IEnumerable<SubjectDto>>.Ok(list));
    }

    // ------------------------------------------------------------
    // GET /api/academic/grades
    // ------------------------------------------------------------
    [HttpGet("grades")]
    public async Task<ActionResult<ApiResponse<IEnumerable<GradeDto>>>> GetGradesList()
    {
        var list = await _context.Grades
            .AsNoTracking()
            .OrderBy(g => g.GradeLevel)
            .ThenBy(g => g.ClassSymbol)
            .Select(g => new GradeDto
            {
                GradeID = g.GradeID,
                GradeLevel = g.GradeLevel,
                ClassSymbol = g.ClassSymbol,
                StudentCount = g.Students.Count
            })
            .ToListAsync();

        return Ok(ApiResponse<IEnumerable<GradeDto>>.Ok(list));
    }

    // ------------------------------------------------------------
    // HELPERS
    // ------------------------------------------------------------

    private async Task<int?> ResolveStudentScopeAsync(int? requestedStudentId)
    {
        if (User.IsInRole(UserRoles.Admin)
            || User.IsInRole(UserRoles.Teacher)
            || User.IsInRole(UserRoles.HeadOfDepartment))
            return requestedStudentId;

        var userIdStr = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (!int.TryParse(userIdStr, out var userId)) return null;

        if (User.IsInRole(UserRoles.Student))
        {
            return await _context.Students
                .Where(s => s.UserID == userId)
                .Select(s => (int?)s.StudentID)
                .FirstOrDefaultAsync();
        }

        if (User.IsInRole(UserRoles.Parent))
        {
            if (requestedStudentId.HasValue)
            {
                var hasAccess = await _context.Students
                    .AnyAsync(s => s.StudentID == requestedStudentId.Value
                                && s.Parents.Any(p => p.UserID == userId));
                if (hasAccess) return requestedStudentId;
            }

            return await _context.Students
                .Where(s => s.Parents.Any(p => p.UserID == userId))
                .Select(s => (int?)s.StudentID)
                .FirstOrDefaultAsync();
        }

        return null;
    }

    private async Task<bool> CanAccessStudentAsync(int studentId)
    {
        if (User.IsInRole(UserRoles.Admin)
            || User.IsInRole(UserRoles.Teacher)
            || User.IsInRole(UserRoles.HeadOfDepartment))
            return true;

        var userIdStr = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (!int.TryParse(userIdStr, out var userId)) return false;

        if (User.IsInRole(UserRoles.Student))
            return await _context.Students.AnyAsync(s => s.StudentID == studentId && s.UserID == userId);

        if (User.IsInRole(UserRoles.Parent))
            return await _context.Students.AnyAsync(s =>
                s.StudentID == studentId && s.Parents.Any(p => p.UserID == userId));

        return false;
    }

    private async Task<decimal?> ComputeAverageAsync(int studentId)
    {
        var results = await _context.AssessmentResults
            .AsNoTracking()
            .Where(r => r.StudentID == studentId
                     && r.Mark != null
                     && r.Assessment.AssessmentStatusID == AssessmentStatusCodes.Published)
            .Select(r => new { Mark = r.Mark.Value, Total = r.Assessment.TotalMarks })
            .ToListAsync();

        if (!results.Any()) return null;
        return results.Sum(x => x.Mark) / results.Sum(x => x.Total) * 100;
    }

    private static string GetTermFromDate(DateOnly date) => date.Month switch
    {
        >= 1 and <= 3 => TermPeriods.Term1,
        >= 4 and <= 6 => TermPeriods.Term2,
        >= 7 and <= 9 => TermPeriods.Term3,
        _ => TermPeriods.Term4
    };
}