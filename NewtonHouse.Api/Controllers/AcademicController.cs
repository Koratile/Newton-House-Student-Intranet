#nullable disable
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NewtonHouse.Core.Data;
using NewtonHouse.Core.Dtos.Academic;
using NewtonHouse.Core.Dtos.Common;
using NewtonHouse.Core.Dtos.People;
using NewtonHouse.Core.Models;

namespace NewtonHouse.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AcademicController(DBContext context) : ControllerBase
{
    private readonly DBContext _context = context;
    // ============================================================
    // ACADEMIC OVERVIEW (for the dashboard / index tab)
    // ============================================================
    [HttpGet("overview")]
    public async Task<ActionResult<ApiResponse<AcademicOverviewDto>>> GetOverview([FromQuery] int? studentId)
    {
        if (studentId is null)
            return BadRequest(ApiResponse<AcademicOverviewDto>.Fail("studentId is required."));

        var id = studentId.Value;

        if (!await _context.Students.AnyAsync(s => s.StudentID == id))
            return NotFound(ApiResponse<AcademicOverviewDto>.NotFound($"Student {id} not found."));

        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        var student = await _context.Students
            .AsNoTracking()
            .Where(s => s.StudentID == id)
            .Select(s => new { s.GradeID })
            .FirstOrDefaultAsync();

        if (student == null)
            return NotFound(ApiResponse<AcademicOverviewDto>.NotFound($"Student {id} not found."));

        var upcoming = await _context.Assessments
            .AsNoTracking()
            .Where(a => a.GradeID == student.GradeID
                     && a.DueDate >= today
                     && a.AssessmentStatusID == 1)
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
            .Select(s => new SubjectDto { SubjectID = s.SubjectID, Description = s.Description, SubjectType = s.SubjectType }).ToListAsync();
        return Ok(ApiResponse<IEnumerable<SubjectDto>>.Ok(subjects));
    }

    [HttpGet("grades")]
    public async Task<ActionResult<ApiResponse<IEnumerable<GradeDto>>>> GetGrades()
    {
        var grades = await _context.Grades.AsNoTracking()
            .Select(g => new GradeDto { GradeID = g.GradeID, GradeLevel = g.GradeLevel, ClassSymbol = g.ClassSymbol, StudentCount = g.Students.Count }).ToListAsync();
        return Ok(ApiResponse<IEnumerable<GradeDto>>.Ok(grades));
    }

    [HttpGet("assessments")]
    public async Task<ActionResult<ApiResponse<IEnumerable<AssessmentDto>>>> GetAssessments()
    {
        var assessments = await _context.Assessments.AsNoTracking().OrderByDescending(a => a.AssessmentDate)
            .Select(a => new AssessmentDto
            {
                AssessmentID = a.AssessmentID,
                AssessmentName = a.AssessmentName,
                AssessmentTypeCode = a.AssessmentType.Code,
                AssessmentStatusCode = a.AssessmentStatus.Code,
                SubjectName = a.Subject.Description,
                GradeName = a.Grade.GradeLevel + " " + a.Grade.ClassSymbol,
                DueDate = a.DueDate,
                TotalMarks = a.TotalMarks
            }).ToListAsync();
        return Ok(ApiResponse<IEnumerable<AssessmentDto>>.Ok(assessments));
    }
    [HttpGet("student/{studentId:int}/assessments")]
    public async Task<ActionResult<ApiResponse<IEnumerable<AssessmentItemDto>>>> GetStudentAssessments(int studentId)
    {
        var gradeId = await _context.Students
            .AsNoTracking()
            .Where(s => s.StudentID == studentId)
            .Select(s => s.GradeID)
            .FirstOrDefaultAsync();

        if (gradeId == 0)
            return NotFound(ApiResponse<IEnumerable<AssessmentItemDto>>.NotFound($"Student {studentId} not found."));

        var assessments = await _context.Assessments
            .AsNoTracking()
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
            })
            .ToListAsync();

        return Ok(ApiResponse<IEnumerable<AssessmentItemDto>>.Ok(assessments));
    }

    [HttpGet("assessments/{id:int}/mark-entry")]
    [Authorize(Roles = "Teacher,Admin,HeadOfDepartment")]
    public async Task<ActionResult<ApiResponse<object>>> GetMarkEntry(int id)
    {
        var assessment = await _context.Assessments.Include(a => a.Subject).Include(a => a.Grade).FirstOrDefaultAsync(a => a.AssessmentID == id);
        if (assessment == null) return NotFound(ApiResponse<object>.NotFound("Assessment not found."));

        var students = await _context.Students.Where(s => s.GradeID == assessment.GradeID)
            .Select(s => new { s.StudentID, Fullname = s.User.FullName, Mark = _context.AssessmentResults.Where(r => r.AssessmentID == id && r.StudentID == s.StudentID).Select(r => r.Mark).FirstOrDefault() }).ToListAsync();

        var result = new
        {
            assessmentID = assessment.AssessmentID,
            assessmentName = assessment.AssessmentName,
            subjectName = assessment.Subject.Description,
            gradeName = assessment.Grade.GradeLevel + " " + assessment.Grade.ClassSymbol,
            totalMarks = assessment.TotalMarks,
            students
        };

        // Returned via ApiResponse<object> so the MVC ApiClient can unwrap .Data consistently
        return Ok(ApiResponse<object>.Ok(result));
    }


    [HttpPost("assessments/{id:int}/marks")]
    [Authorize(Roles = "Teacher,Admin,HeadOfDepartment")]
    public async Task<ActionResult<ApiResponse<object>>> SaveMarks(int id, [FromBody] MarkEntryRequestDto request)
    {
        foreach (var item in request.Marks)
        {
            var existing = await _context.AssessmentResults.FirstOrDefaultAsync(r => r.AssessmentID == id && r.StudentID == item.StudentID);
            if (existing != null) { existing.Mark = item.Mark; existing.RecordedAt = DateTime.UtcNow; }
            else if (item.Mark.HasValue) { _context.AssessmentResults.Add(new AssessmentResult { AssessmentID = id, StudentID = item.StudentID, Mark = item.Mark, RecordedAt = DateTime.UtcNow }); }
        }
        await _context.SaveChangesAsync();
        return Ok(ApiResponse<object>.Ok(null, "Marks saved."));
    }

    [HttpGet("timetables/grade/{gradeId:int}")]
    public async Task<ActionResult<ApiResponse<IEnumerable<TimetableDto>>>> GetTimetable(int gradeId)
    {
        var list = await _context.Timetables.AsNoTracking().Where(t => t.GradeID == gradeId)
            .OrderBy(t => t.DayOfWeek).ThenBy(t => t.Period)
            .Select(t => new TimetableDto { TimetableID = t.TimetableID, SubjectName = t.Subject.Description, StaffName = t.Staff.User.FullName, DayOfWeek = (Core.Data.DayOfWeek)t.DayOfWeek, Period = (Period)t.Period, StartTime = t.StartTime, EndTime = t.EndTime, LocationName = t.Location != null ? t.Location.LocationName : "TBA" }).ToListAsync();
        return Ok(ApiResponse<IEnumerable<TimetableDto>>.Ok(list));
    }

    // --- Student Academic Specific (For MVC Tabs) ---
    [HttpGet("student/{studentId:int}/subjects")]
    public async Task<ActionResult<ApiResponse<IEnumerable<SubjectSummaryDto>>>> GetStudentSubjects(int studentId)
    {
        var subjects = await _context.StudentSubjects.AsNoTracking().Where(ss => ss.StudentID == studentId)
            .Select(ss => new SubjectSummaryDto
            {
                SubjectID = ss.SubjectID,
                SubjectName = ss.Subject.Description,
                Description = ss.Subject.SubjectType,
                TeacherName = _context.StaffSubjects.Where(st => st.SubjectID == ss.SubjectID && st.GradeID == ss.Student.GradeID).Select(st => st.Staff.User.FullName).FirstOrDefault() ?? "Unassigned",
                CurrentMark = _context.AssessmentResults.Where(r => r.StudentID == studentId && r.Assessment.SubjectID == ss.SubjectID && r.Mark != null).Average(r => (double?)r.Mark) ?? 0
            }).ToListAsync();
        return Ok(ApiResponse<IEnumerable<SubjectSummaryDto>>.Ok(subjects));
    }

    [HttpGet("student/{studentId:int}/marks")]
    public async Task<ActionResult<ApiResponse<IEnumerable<MarkRecordDto>>>> GetStudentMarks(int studentId)
    {
        var marks = await _context.AssessmentResults.AsNoTracking().Where(r => r.StudentID == studentId && r.Mark != null)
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

    [HttpGet("student/{studentId:int}/trends")]
    public async Task<ActionResult<ApiResponse<IEnumerable<AcademicTrendPointDto>>>> GetStudentTrends(int studentId)
    {
        var results = await _context.AssessmentResults.AsNoTracking().Where(r => r.StudentID == studentId && r.Mark != null)
            .Select(r => new { Term = GetTermFromDate(r.Assessment.AssessmentDate), Mark = r.Mark.Value, Total = r.Assessment.TotalMarks }).ToListAsync();

        var trend = results.GroupBy(x => x.Term).Select(g => new AcademicTrendPointDto { Term = g.Key, OverallAverage = g.Sum(x => x.Mark) / g.Sum(x => x.Total) * 100 }).ToList();
        foreach (var t in TermPeriods.All) { if (!trend.Any(x => x.Term == t)) trend.Add(new AcademicTrendPointDto { Term = t, OverallAverage = 0 }); }
        return Ok(ApiResponse<IEnumerable<AcademicTrendPointDto>>.Ok(trend.OrderBy(t => t.Term).ToList()));
    }

    [HttpGet("student/{studentId:int}/report-cards")]
    public async Task<ActionResult<ApiResponse<IEnumerable<ReportCardSummaryDto>>>> GetStudentReportCards(int studentId)
    {
        var cards = await _context.vw_ReportCardSummaries.AsNoTracking().Where(r => r.StudentID == studentId)
            .OrderByDescending(r => r.AcademicYear).ThenByDescending(r => r.Term)
            .Select(r => new ReportCardSummaryDto { ReportCardID = r.ReportCardID, StudentID = r.StudentID, Term = r.Term, AcademicYear = r.AcademicYear, GradeName = r.GradeName, OverallAverage = r.OverallAverage, StatusCode = r.StatusCode, PublishedAt = r.PublishedAt }).ToListAsync();
        return Ok(ApiResponse<IEnumerable<ReportCardSummaryDto>>.Ok(cards));
    }
    [HttpGet("student/{studentId:int}/teachers")]
    public async Task<ActionResult<ApiResponse<IEnumerable<TeacherSummaryDto>>>> GetStudentTeachers(int studentId)
    {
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
    public async Task<ActionResult<ApiResponse<IEnumerable<TeacherCommentDto>>>> GetStudentComments(int studentId)
    {
        var comments = await _context.TeacherComments.AsNoTracking()
            .Where(c => c.StudentID == studentId)
            .OrderByDescending(c => c.CommentDate)
            .Select(c => new TeacherCommentDto
            {
                CommentID = c.CommentID,
                CommentText = c.CommentText,
                CommentDate = c.CommentDate,
                StaffName = c.Staff.User.FullName
            })
            .ToListAsync();
        return Ok(ApiResponse<IEnumerable<TeacherCommentDto>>.Ok(comments));
    }

    private static string GetTermFromDate(DateOnly date) => date.Month switch
    {
        >= 1 and <= 3 => TermPeriods.Term1,
        >= 4 and <= 6 => TermPeriods.Term2,
        >= 7 and <= 9 => TermPeriods.Term3,
        _ => TermPeriods.Term4
    };
}

public class MarkEntryItemDto 
{   
    public int StudentID { get; set; } 
    public decimal? Mark { get; set; } 
}
public class MarkEntryRequestDto 
{ 
    public List<MarkEntryItemDto> Marks { get; set; } = new();
}