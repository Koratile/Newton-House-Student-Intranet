#nullable disable
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NewtonHouse.Core.Clients;
using NewtonHouse.Core.Dtos.Academic;
using NewtonHouse.Core.Dtos.People;
using NewtonHouse.ViewModels;
using System.Text.Json;

namespace NewtonHouse.Controllers;

[Authorize]
public class AcademicController(ApiClient _api) : Controller
{
    // ------------------------------------------------------------
    // HELPERS
    // ------------------------------------------------------------
    private async Task<int?> ResolveIdAsync(int? requested)
    {
        if (User.IsInRole("Admin") || User.IsInRole("Teacher")) return requested ?? 1;
        var userIdStr = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (!int.TryParse(userIdStr, out var userId)) return null;

        if (User.IsInRole("Student")) return await _api.GetAsync<int?>($"api/people/students/by-user/{userId}");
        if (User.IsInRole("Parent")) return requested ?? await _api.GetAsync<int?>($"api/people/students/by-parent-user/{userId}");
        return null;
    }

    private async Task LoadHeaderAsync(int studentId)
    {
        var student = await _api.GetAsync<StudentDto>($"api/people/students/{studentId}");
        if (student != null)
        {
            ViewBag.StudentName = student.Fullname;
            ViewBag.Grade = $"{student.GradeLevel} {student.ClassSymbol}".Trim();
            ViewBag.ClassTeacher = student.ClassTeacher ?? "—";
            ViewBag.OverallAverage = (double)(student.AttendanceRate ?? 0);
        }
    }

    // ------------------------------------------------------------
    // THE 9 TABS
    // ------------------------------------------------------------
    public async Task<IActionResult> Index(int? studentId)
    {
        var id = await ResolveIdAsync(studentId);
        if (id is null) return Forbid();
        await LoadHeaderAsync(id.Value);

        var dto = await _api.GetAsync<AcademicOverviewDto>($"api/academic/overview?studentId={id}");
        var vm = new AcademicOverviewDto
        {
            OverallAverage = (decimal?)(double)(dto?.OverallAverage ?? 0),
            SubjectCount = dto?.SubjectCount ?? 0,
            UpcomingAssessmentCount = dto?.UpcomingAssessmentCount ?? 0,
            UpcomingAssessments = (dto?.UpcomingAssessments ?? []).Select(a => new AssessmentItemDto
            {
                AssessmentName = a.AssessmentName,
                SubjectName = a.SubjectName,
                TypeCode = a.TypeCode,
                DueDate = a.DueDate ?? DateOnly.FromDateTime(DateTime.Today)
            }).ToList()
        };
        return View(vm);
    }

    public async Task<IActionResult> Subjects(int? studentId)
    {
        var id = await ResolveIdAsync(studentId);
        if (id is null) return Forbid();
        await LoadHeaderAsync(id.Value);

        var data = await _api.GetAsync<List<SubjectSummaryDto>>($"api/academic/student/{id}/subjects");
        var vms = (data ?? []).Select(d => new SubjectSummaryDto
        {
            SubjectName = d.SubjectName,
            TeacherName = d.TeacherName,
            Description = d.Description,
            CurrentMark = d.CurrentMark
        }).ToList();
        return View(vms);
    }

    public async Task<IActionResult> Marks(int? studentId)
    {
        var id = await ResolveIdAsync(studentId);
        if (id is null) return Forbid();
        await LoadHeaderAsync(id.Value);

        var data = await _api.GetAsync<List<MarkRecordDto>>($"api/academic/student/{id}/marks");
        var vms = (data ?? []).Select(d => new MarkRecordDto
        {
            Subject = d.Subject,
            AssessmentName = d.AssessmentName,
            AssessmentType = d.AssessmentType,
            MarkObtained = (double)d.MarkObtained,
            TotalMarks = (double)d.TotalMarks,
            DateRecorded = d.DateRecorded
        }).ToList();
        return View(vms);
    }

    public async Task<IActionResult> Assessments(int? studentId)
    {
        var id = await ResolveIdAsync(studentId);
        if (id is null) return Forbid();
        await LoadHeaderAsync(id.Value);

        var data = await _api.GetAsync<List<AssessmentItemDto>>($"api/academic/student/{id}/assessments");
        var vms = (data ?? []).Select(d => new AssessmentItemDto
        {
            AssessmentID = d.AssessmentID,
            AssessmentName = d.AssessmentName,
            SubjectName = d.SubjectName,
            TypeCode = d.TypeCode,
            TotalMarks = (int)d.TotalMarks,
            DueDate = d.DueDate ?? DateOnly.FromDateTime(DateTime.Today),
            IsCompleted = d.DueDate.HasValue && d.DueDate.Value < DateOnly.FromDateTime(DateTime.Today)
        }).ToList();
        return View(vms);
    }

    public async Task<IActionResult> Trends(int? studentId)
    {
        var id = await ResolveIdAsync(studentId);
        if (id is null) return Forbid();
        await LoadHeaderAsync(id.Value);

        var data = await _api.GetAsync<List<AcademicTrendPointDto>>($"api/academic/student/{id}/trends");
        var vms = (data ?? []).Select(t => new AcademicTrendPointDto { Term = t.Term, OverallAverage = (decimal)(double)t.OverallAverage }).ToList();
        ViewBag.SubjectTrends = new List<SubjectTrendDto>();
        return View(vms);
    }

    public async Task<IActionResult> ReportCards(int? studentId)
    {
        var id = await ResolveIdAsync(studentId);
        if (id is null) return Forbid();
        await LoadHeaderAsync(id.Value);

        var data = await _api.GetAsync<List<ReportCardSummaryDto>>($"api/academic/student/{id}/report-cards");
        var vms = (data ?? []).Select(d => new ReportCardSummaryDto
        {
            ReportCardID = d.ReportCardID,
            Term = d.Term,
            AcademicYear = d.AcademicYear,
            GradeName = d.GradeName,
            OverallAverage = d.OverallAverage,
            StatusCode = d.StatusCode,
            PublishedAt = d.PublishedAt
        }).ToList();
        return View(vms);
    }

    public async Task<IActionResult> Comments(int? studentId)
    {
        var id = await ResolveIdAsync(studentId);
        if (id is null) return Forbid();
        await LoadHeaderAsync(id.Value);

        var data = await _api.GetAsync<List<TeacherCommentDto>>($"api/academic/student/{id}/comments");
        var vms = (data ?? []).Select(c => new TeacherCommentDto
        {
            StaffName = c.StaffName,
            CommentText = c.CommentText,
            CommentDate = c.CommentDate
        }).ToList();
        return View(vms);
    }

    public async Task<IActionResult> LearningSupport(int? studentId)
    {
        var id = await ResolveIdAsync(studentId);
        if (id is null) return Forbid();
        await LoadHeaderAsync(id.Value);

        var data = await _api.GetAsync<List<LearningSupportUpdateDto>>($"api/wellness/student/{id}/support");
        var vms = (data ?? []).Select(d => new LearningSupportUpdateDto
        {
            UpdateID = d.UpdateID,
            Title = d.Title,
            CategoryID = d.CategoryID,
            Update = d.Update,
            SupportStaff = d.SupportStaff,
            DatePosted = d.DatePosted
        }).ToList();
        return View(vms);
    }

    // ------------------------------------------------------------
    // MARK ENTRY 
    // ------------------------------------------------------------

    [Authorize(Roles = "Teacher,Admin,HeadOfDepartment")]
    public async Task<IActionResult> EnterMarks(int assessmentId)
    {
        var data = await _api.GetAsync<JsonElement>($"api/academic/assessments/{assessmentId}/mark-entry");
        ViewBag.AssessmentID = assessmentId;
        ViewBag.Data = data;
        return View(); 
    }

    [HttpPost]
    [Authorize(Roles = "Teacher,Admin,HeadOfDepartment")]
    public async Task<IActionResult> SaveMarks(int assessmentId, [FromForm] string marksJson)
    {
        try
        {
            var marks = JsonSerializer.Deserialize<List<MarkEntryItemDto>>(marksJson);
            var payload = new { marks };
            await _api.PostAsync<object, object>($"api/academic/assessments/{assessmentId}/marks", payload);
            return Json(new { success = true });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, error = ex.Message });
        }
    }

   
}