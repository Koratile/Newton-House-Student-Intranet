#nullable disable
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NewtonHouse.Core.Data;
using NewtonHouse.Core.Dtos.Academic;
using NewtonHouse.Core.Dtos.Common;
using NewtonHouse.Core.Dtos.People;
using NewtonHouse.Core.Models;
using NewtonHouse.Core.Services;

namespace NewtonHouse.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AcademicController(DBContext context, IAcademicsService academicsService, ILogger<AcademicController> logger) : ControllerBase
{
    private readonly DBContext _context = context;
    private readonly IAcademicsService _academicsService = academicsService;
    private readonly ILogger<AcademicController> _logger = logger;

    // ============================================================
    // AUTHORIZATION HELPER
    // ============================================================
    private async Task<bool> CallerMayAccessStudentAsync(int studentId)
    {
        var callerId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        if (User.IsInRole("Admin") || User.IsInRole("HeadOfDepartment") || User.IsInRole("Teacher"))
            return true;

        if (User.IsInRole("Student"))
        {
            var selfId = await _context.Students
                .Where(s => s.UserID == callerId)
                .Select(s => (int?)s.StudentID)
                .FirstOrDefaultAsync();
            return selfId == studentId;
        }

        if (User.IsInRole("Parent"))
        {
            return await _context.Parents
                .Where(p => p.UserID == callerId)
                .SelectMany(p => p.Students)
                .AnyAsync(s => s.StudentID == studentId);
        }

        return false;
    }

    // ============================================================
    // ACADEMIC OVERVIEW
    // ============================================================
    [HttpGet("overview")]
    public async Task<ActionResult<ApiResponse<AcademicOverviewDto>>> GetOverview([FromQuery] int? studentId)
    {
        if (studentId is null)
            return BadRequest(ApiResponse<AcademicOverviewDto>.Fail("studentId is required."));

        var id = studentId.Value;

        if (!await CallerMayAccessStudentAsync(id))
            return Forbid();

        var student = await _context.Students
            .AsNoTracking()
            .Where(s => s.StudentID == id)
            .Select(s => new { s.GradeID })
            .FirstOrDefaultAsync();

        if (student is null)
            return NotFound(ApiResponse<AcademicOverviewDto>.NotFound($"Student {id} not found."));

        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        var upcoming = await _context.Assessments
            .AsNoTracking()
            .Where(a => a.GradeID == student.GradeID
                     && a.DueDate.HasValue
                     && a.DueDate.Value >= today
                     && a.AssessmentStatusID == AssessmentStatusCodes.Published)
            .OrderBy(a => a.DueDate)
            .Take(5)
            .Select(a => new AssessmentItemDto
            {
                AssessmentID = a.AssessmentID,
                AssessmentName = a.AssessmentName,
                Subject = a.Subject.Description,
                DueDate = a.DueDate,          // DateOnly? → DateOnly?
                TotalMarks = a.TotalMarks,       // decimal → decimal (was cast to int)
                Type = a.AssessmentType.Code
            })
            .ToListAsync();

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

    [HttpGet("subjects")]
    public async Task<ActionResult<ApiResponse<IEnumerable<SubjectDto>>>> GetSubjects()
    {
        var subjects = await _context.Subjects.AsNoTracking()
            .Select(s => new SubjectDto
            {
                SubjectID = s.SubjectID,
                Description = s.Description,
                SubjectType = s.SubjectType
            })
            .ToListAsync();
        return Ok(ApiResponse<IEnumerable<SubjectDto>>.Ok(subjects));
    }

    [HttpGet("grades")]
    public async Task<ActionResult<ApiResponse<IEnumerable<GradeDto>>>> GetGrades()
    {
        var grades = await _context.Grades.AsNoTracking()
            .Select(g => new GradeDto
            {
                GradeID = g.GradeID,
                GradeLevel = g.GradeLevel,
                ClassSymbol = g.ClassSymbol,
                StudentCount = g.Students.Count
            })
            .ToListAsync();
        return Ok(ApiResponse<IEnumerable<GradeDto>>.Ok(grades));
    }

    // ============================================================
    // ASSESSMENT LOOKUPS / LIST
    // ============================================================
    [HttpGet("assessment-types")]
    public async Task<ActionResult<ApiResponse<IEnumerable<AssessmentTypeDto>>>> GetAssessmentTypes()
    {
        var types = await _context.AssessmentTypes.AsNoTracking()
            .OrderBy(t => t.SortOrder)
            .Select(t => new AssessmentTypeDto
            {
                AssessmentTypeID = t.AssessmentTypeID,
                Code = t.Code,
                DisplayName = t.DisplayName,
                SortOrder = t.SortOrder
            })
            .ToListAsync();
        return Ok(ApiResponse<IEnumerable<AssessmentTypeDto>>.Ok(types));
    }

    [HttpGet("assessment-statuses")]
    public async Task<ActionResult<ApiResponse<IEnumerable<AssessmentStatusDto>>>> GetAssessmentStatuses()
    {
        var statuses = await _context.AssessmentStatuses.AsNoTracking()
            .OrderBy(s => s.SortOrder)
            .Select(s => new AssessmentStatusDto
            {
                AssessmentStatusID = s.AssessmentStatusID,
                Code = s.Code,
                DisplayName = s.DisplayName,
                SortOrder = s.SortOrder
            })
            .ToListAsync();
        return Ok(ApiResponse<IEnumerable<AssessmentStatusDto>>.Ok(statuses));
    }

    [HttpGet("assessments")]
    public async Task<ActionResult<ApiResponse<IEnumerable<AssessmentDto>>>> GetAssessments()
    {
        var assessments = await _context.Assessments.AsNoTracking()
            .OrderByDescending(a => a.AssessmentDate)
            .Select(a => new AssessmentDto
            {
                AssessmentID = a.AssessmentID,
                AssessmentName = a.AssessmentName,
                AssessmentTypeID = a.AssessmentTypeID,
                AssessmentTypeCode = a.AssessmentType.Code,
                AssessmentTypeName = a.AssessmentType.DisplayName,
                AssessmentStatusID = a.AssessmentStatusID,
                AssessmentStatusCode = a.AssessmentStatus.Code,
                AssessmentStatusName = a.AssessmentStatus.DisplayName,
                AssessmentDate = a.AssessmentDate,           // DateOnly → DateOnly
                DueDate = a.DueDate,                  // DateOnly? → DateOnly?
                TotalMarks = a.TotalMarks,
                GradeID = a.GradeID,
                GradeName = a.Grade.GradeLevel + " " + a.Grade.ClassSymbol,
                SubjectID = a.SubjectID,
                SubjectName = a.Subject.Description,
                CreatedByStaffID = a.CreatedByStaffID,
                CreatedByName = a.CreatedByStaff != null ? a.CreatedByStaff.User.FullName : null,
                CreatedAt = a.CreatedAt
            })
            .ToListAsync();
        return Ok(ApiResponse<IEnumerable<AssessmentDto>>.Ok(assessments));
    }

    [HttpGet("assessments/{assessmentId:int}")]
    public async Task<ActionResult<ApiResponse<AssessmentDto>>> GetAssessment(int assessmentId)
    {
        var a = await _context.Assessments.AsNoTracking()
            .Include(x => x.Grade)
            .Include(x => x.Subject)
            .Include(x => x.AssessmentType)
            .Include(x => x.AssessmentStatus)
            .Include(x => x.CreatedByStaff).ThenInclude(s => s.User)
            .FirstOrDefaultAsync(x => x.AssessmentID == assessmentId);

        if (a is null)
            return NotFound(ApiResponse<AssessmentDto>.NotFound("Assessment not found."));

        var dto = new AssessmentDto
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
            SubjectName = a.Subject?.Description,
            CreatedByStaffID = a.CreatedByStaffID,
            CreatedByName = a.CreatedByStaff?.User?.FullName,
            CreatedAt = a.CreatedAt
        };

        return Ok(ApiResponse<AssessmentDto>.Ok(dto));
    }

    // ============================================================
    // CREATE ASSESSMENT (HOD of subject / Teacher allocated / Admin)
    // ============================================================
    [HttpPost("assessments")]
    [Authorize(Roles = "Admin,Teacher,HeadOfDepartment")]
    public async Task<ActionResult<ApiResponse<AssessmentDto>>> CreateAssessment([FromBody] CreateAssessmentDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        try
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var result = await _academicsService.CreateAssignmentAsync(dto, userId);
            return Ok(ApiResponse<AssessmentDto>.Ok(result, "Assessment created."));
        }
        catch (UnauthorizedAccessException ex)
        {
            return StatusCode(403, ApiResponse<AssessmentDto>.Fail(ex.Message));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ApiResponse<AssessmentDto>.Fail(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error creating assessment");
            return StatusCode(500, ApiResponse<AssessmentDto>.Fail("An error occurred. Please try again."));
        }
    }

    [HttpGet("student/{studentId:int}/assessments")]
    public async Task<ActionResult<ApiResponse<IEnumerable<AssessmentItemDto>>>> GetStudentAssessments(int studentId)
    {
        if (!await CallerMayAccessStudentAsync(studentId))
            return Forbid();

        var gradeId = await _context.Students
            .AsNoTracking()
            .Where(s => s.StudentID == studentId)
            .Select(s => s.GradeID)
            .FirstOrDefaultAsync();

        if (gradeId == 0)
            return NotFound(ApiResponse<IEnumerable<AssessmentItemDto>>.NotFound($"Student {studentId} not found."));

        var assessments = await _context.Assessments
            .AsNoTracking()
            .Where(a => a.GradeID == gradeId && a.AssessmentStatusID == AssessmentStatusCodes.Published)
            .OrderBy(a => a.DueDate)
            .Select(a => new AssessmentItemDto
            {
                AssessmentID = a.AssessmentID,
                AssessmentName = a.AssessmentName,
                Subject = a.Subject.Description,
                DueDate = a.DueDate,      // DateOnly? → DateOnly?
                TotalMarks = a.TotalMarks,   // decimal, no truncation
                Type = a.AssessmentType.Code
            })
            .ToListAsync();

        return Ok(ApiResponse<IEnumerable<AssessmentItemDto>>.Ok(assessments));
    }

    // ============================================================
    // MARK ENTRY
    // ============================================================
    [HttpGet("assessments/{assessmentId:int}/mark-entry")]
    [Authorize(Roles = "Teacher,Admin,HeadOfDepartment")]
    public async Task<ActionResult<ApiResponse<object>>> GetMarkEntry(int assessmentId)
    {
        var assessment = await _context.Assessments
            .Include(a => a.Subject)
            .Include(a => a.Grade)
            .FirstOrDefaultAsync(a => a.AssessmentID == assessmentId);

        if (assessment is null)
            return NotFound(ApiResponse<object>.NotFound("Assessment not found."));

        var students = await _context.Students
            .Where(s => s.GradeID == assessment.GradeID)
            .Select(s => new
            {
                s.StudentID,
                Fullname = s.User.FullName,
                Mark = _context.AssessmentResults
                    .Where(r => r.AssessmentID == assessmentId && r.StudentID == s.StudentID)
                    .Select(r => r.Mark)
                    .FirstOrDefault()
            })
            .ToListAsync();

        var result = new
        {
            assessmentID = assessment.AssessmentID,
            assessmentName = assessment.AssessmentName,
            subjectName = assessment.Subject.Description,
            gradeName = assessment.Grade.GradeLevel + " " + assessment.Grade.ClassSymbol,
            totalMarks = assessment.TotalMarks,
            students
        };

        return Ok(ApiResponse<object>.Ok(result));
    }

    [HttpPost("assessments/{assessmentId:int}/marks")]
    [Authorize(Roles = "Teacher,Admin,HeadOfDepartment")]
    public async Task<ActionResult<ApiResponse<object>>> SaveMarks(int assessmentId, [FromBody] MarkEntryRequestDto request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        try
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            await _academicsService.UploadMarksAsync(assessmentId, request, userId);
            return Ok(ApiResponse<object>.Ok(null, "Marks saved."));
        }
        catch (UnauthorizedAccessException ex)
        {
            return StatusCode(403, ApiResponse<object>.Fail(ex.Message));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ApiResponse<object>.Fail(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error saving marks for assessment {AssessmentId}", assessmentId);
            return StatusCode(500, ApiResponse<object>.Fail("An error occurred. Please try again."));
        }
    }

    // ============================================================
    // APPROVE MARKS (HOD / Principal / Admin)
    // ============================================================
    [HttpPost("assessments/{assessmentId:int}/approve")]
    [Authorize(Roles = "Admin,HeadOfDepartment")]
    public async Task<ActionResult<ApiResponse<object>>> ApproveMarks(int assessmentId)
    {
        try
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            await _academicsService.ApproveMarksAsync(assessmentId, userId);
            return Ok(ApiResponse<object>.Ok(null, "Marks approved and published."));
        }
        catch (UnauthorizedAccessException ex)
        {
            return StatusCode(403, ApiResponse<object>.Fail(ex.Message));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ApiResponse<object>.Fail(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error approving marks for assessment {AssessmentId}", assessmentId);
            return StatusCode(500, ApiResponse<object>.Fail("An error occurred. Please try again."));
        }
    }

    // ============================================================
    // PENDING / TEACHER ASSESSMENTS
    // ============================================================
    [HttpGet("assessments/pending")]
    [Authorize(Roles = "Admin,HeadOfDepartment")]
    public async Task<ActionResult<ApiResponse<IEnumerable<AssessmentDto>>>> GetPending()
    {
        try
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var list = await _academicsService.GetPendingAssessmentsAsync(userId);
            return Ok(ApiResponse<IEnumerable<AssessmentDto>>.Ok(list));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error loading pending assessments");
            return StatusCode(500, ApiResponse<IEnumerable<AssessmentDto>>.Fail("An error occurred."));
        }
    }

    [HttpGet("assessments/my")]
    [Authorize(Roles = "Teacher,HeadOfDepartment,Admin")]
    public async Task<ActionResult<ApiResponse<IEnumerable<AssessmentDto>>>> GetMyAssessments()
    {
        try
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var list = await _academicsService.GetTeacherAssessmentsAsync(userId);
            return Ok(ApiResponse<IEnumerable<AssessmentDto>>.Ok(list));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error loading teacher assessments");
            return StatusCode(500, ApiResponse<IEnumerable<AssessmentDto>>.Fail("An error occurred."));
        }
    }

    // ============================================================
    // TIMETABLES
    // ============================================================
    [HttpGet("timetables/grade/{gradeId:int}")]
    public async Task<ActionResult<ApiResponse<IEnumerable<TimetableDto>>>> GetTimetable(int gradeId)
    {
        var list = await _context.Timetables.AsNoTracking()
            .Where(t => t.GradeID == gradeId)
            .OrderBy(t => t.DayOfWeek).ThenBy(t => t.Period)
            .Select(t => new TimetableDto
            {
                TimetableID = t.TimetableID,
                SubjectName = t.Subject.Description,
                StaffName = t.Staff.User.FullName,
                DayOfWeek = (Core.Data.DayOfWeek)t.DayOfWeek,
                Period = (Period)t.Period,
                StartTime = t.StartTime,
                EndTime = t.EndTime,
                LocationName = t.Location != null ? t.Location.LocationName : "TBA"
            })
            .ToListAsync();

        return Ok(ApiResponse<IEnumerable<TimetableDto>>.Ok(list));
    }

    // ============================================================
    // STUDENT ACADEMIC TABS
    // ============================================================
    [HttpGet("student/{studentId:int}/subjects")]
    public async Task<ActionResult<ApiResponse<IEnumerable<SubjectSummaryDto>>>> GetStudentSubjects(int studentId)
    {
        if (!await CallerMayAccessStudentAsync(studentId))
            return Forbid();

        var subjects = await _context.StudentSubjects.AsNoTracking()
            .Where(ss => ss.StudentID == studentId)
            .Select(ss => new SubjectSummaryDto
            {
                SubjectID = ss.SubjectID,
                SubjectName = ss.Subject.Description,
                Description = ss.Subject.SubjectType,
                TeacherName = _context.StaffSubjects
                    .Where(st => st.SubjectID == ss.SubjectID && st.GradeID == ss.Student.GradeID)
                    .Select(st => st.Staff.User.FullName)
                    .FirstOrDefault() ?? "Unassigned",
                CurrentMark = _context.AssessmentResults
                    .Where(r => r.StudentID == studentId
                             && r.Assessment.SubjectID == ss.SubjectID
                             && r.Mark != null)
                    .Average(r => (double?)r.Mark) ?? 0
            })
            .ToListAsync();

        return Ok(ApiResponse<IEnumerable<SubjectSummaryDto>>.Ok(subjects));
    }

    [HttpGet("student/{studentId:int}/marks")]
    public async Task<ActionResult<ApiResponse<IEnumerable<MarkRecordDto>>>> GetStudentMarks(int studentId)
    {
        if (!await CallerMayAccessStudentAsync(studentId))
            return Forbid();

        var marks = await _context.AssessmentResults.AsNoTracking()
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

    [HttpGet("student/{studentId:int}/trends")]
    public async Task<ActionResult<ApiResponse<IEnumerable<AcademicTrendPointDto>>>> GetStudentTrends(int studentId)
    {
        if (!await CallerMayAccessStudentAsync(studentId))
            return Forbid();

        var results = await _context.AssessmentResults.AsNoTracking()
            .Where(r => r.StudentID == studentId && r.Mark != null)
            .Select(r => new
            {
                r.Assessment.AssessmentDate,       // DateOnly — no conversion
                Mark = r.Mark.Value,
                Total = r.Assessment.TotalMarks
            })
            .ToListAsync();

        var trend = results
            .GroupBy(x => GetTermFromDate(x.AssessmentDate))
            .Select(g => new AcademicTrendPointDto
            {
                Term = g.Key,
                OverallAverage = g.Sum(x => x.Mark) / g.Sum(x => x.Total) * 100
            })
            .ToList();

        foreach (var t in TermPeriods.All)
        {
            if (!trend.Any(x => x.Term == t))
                trend.Add(new AcademicTrendPointDto { Term = t, OverallAverage = 0 });
        }

        return Ok(ApiResponse<IEnumerable<AcademicTrendPointDto>>.Ok(trend.OrderBy(t => t.Term).ToList()));
    }

    [HttpGet("student/{studentId:int}/report-cards")]
    public async Task<ActionResult<ApiResponse<IEnumerable<ReportCardSummaryDto>>>> GetStudentReportCards(int studentId)
    {
        if (!await CallerMayAccessStudentAsync(studentId))
            return Forbid();

        var cards = await _context.vw_ReportCardSummaries.AsNoTracking()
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
            })
            .ToListAsync();

        return Ok(ApiResponse<IEnumerable<ReportCardSummaryDto>>.Ok(cards));
    }

    [HttpGet("student/{studentId:int}/teachers")]
    public async Task<ActionResult<ApiResponse<IEnumerable<TeacherSummaryDto>>>> GetStudentTeachers(int studentId)
    {
        if (!await CallerMayAccessStudentAsync(studentId))
            return Forbid();

        var teachers = await _context.StaffSubjects
            .AsNoTracking()
            .Where(ss => _context.StudentSubjects.Any(s =>
                s.StudentID == studentId && s.SubjectID == ss.SubjectID))
            .Select(ss => new TeacherSummaryDto
            {
                StaffID = ss.StaffID,
                FullName = ss.Staff.User.FullName,
                Subject = ss.Subject.Description,
                Email = ss.Staff.User.Email,
                Phone = ss.Staff.ContactNumber,
                Office = "—",
                ConsultationHours = "By appointment"
            })
            .Distinct()
            .ToListAsync();

        return Ok(ApiResponse<IEnumerable<TeacherSummaryDto>>.Ok(teachers));
    }

    [HttpGet("student/{studentId:int}/comments")]
    public async Task<ActionResult<ApiResponse<IEnumerable<TeacherCommentSummaryDto>>>> GetStudentComments(int studentId)
    {
        if (!await CallerMayAccessStudentAsync(studentId))
            return Forbid();

        var comments = await _context.TeacherComments.AsNoTracking()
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

    // ============================================================
    private static string GetTermFromDate(DateOnly date) => date.Month switch
    {
        >= 1 and <= 3 => TermPeriods.Term1,
        >= 4 and <= 6 => TermPeriods.Term2,
        >= 7 and <= 9 => TermPeriods.Term3,
        _ => TermPeriods.Term4
    };
}