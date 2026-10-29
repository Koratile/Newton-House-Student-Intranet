#nullable disable
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NewtonHouse.Core.Clients;
using NewtonHouse.Core.Dtos.Academic;
using NewtonHouse.Core.Dtos.People;
using NewtonHouse.ViewModels;

namespace NewtonHouse.Controllers;

[Authorize]
public class AcademicController(ApiClient _api, ILogger<AcademicController> logger) : Controller
{
    private readonly ApiClient _api = _api;
    private readonly ILogger<AcademicController> _logger = logger;

    // ------------------------------------------------------------
    // HELPERS
    // ------------------------------------------------------------
    private async Task<int?> ResolveIdAsync(int? requested)
    {
        if (User.IsInRole("Admin") || User.IsInRole("Teacher")) return requested;

        var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!int.TryParse(userIdStr, out var userId)) return null;

        try
        {
            if (User.IsInRole("Student"))
                return await _api.GetAsync<int?>($"api/people/students/by-user/{userId}");

            if (User.IsInRole("Parent"))
                return requested ?? await _api.GetAsync<int?>($"api/people/students/by-parent-user/{userId}");
        }
        catch (HttpRequestException ex)
        {
            _logger.LogWarning(ex, "Could not resolve student for user {UserId}", userId);
        }

        return null;
    }

    private async Task LoadHeaderAsync(int studentId)
    {
        try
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
        catch (HttpRequestException ex)
        {
            _logger.LogWarning(ex, "Could not load header for student {StudentId}", studentId);
        }
    }

    // ------------------------------------------------------------
    // THE 9 TABS
    // ------------------------------------------------------------
    public async Task<IActionResult> Index(int? studentId)
    {
        var id = await ResolveIdAsync(studentId);
        if (id is null)
        {
            TempData["Error"] = "Please select a student.";
            return RedirectToAction("Students", "People");
        }

        await LoadHeaderAsync(id.Value);

        var dto = await _api.GetAsync<AcademicOverviewDto>($"api/academic/overview?studentId={id}");
        return View(dto ?? new AcademicOverviewDto());
    }

    public async Task<IActionResult> Subjects(int? studentId)
    {
        var id = await ResolveIdAsync(studentId);
        if (id is null) return Forbid();

        await LoadHeaderAsync(id.Value);

        var data = await _api.GetAsync<List<SubjectSummaryDto>>($"api/academic/student/{id}/subjects");
        return View(data ?? []);
    }

    public async Task<IActionResult> Marks(int? studentId)
    {
        var id = await ResolveIdAsync(studentId);
        if (id is null) return Forbid();

        await LoadHeaderAsync(id.Value);

        var data = await _api.GetAsync<List<MarkRecordDto>>($"api/academic/student/{id}/marks");
        return View(data ?? []);
    }

    public async Task<IActionResult> Assessments(int? studentId)
    {
        var id = await ResolveIdAsync(studentId);
        if (id is null) return Forbid();

        await LoadHeaderAsync(id.Value);

        var data = await _api.GetAsync<List<AssessmentItemDto>>($"api/academic/student/{id}/assessments");
        return View(data ?? []);
    }

    public async Task<IActionResult> Trends(int? studentId)
    {
        var id = await ResolveIdAsync(studentId);
        if (id is null) return Forbid();

        await LoadHeaderAsync(id.Value);

        var data = await _api.GetAsync<List<AcademicTrendPointDto>>($"api/academic/student/{id}/trends");
        return View(data ?? []);
    }

    public async Task<IActionResult> ReportCards(int? studentId)
    {
        var id = await ResolveIdAsync(studentId);
        if (id is null) return Forbid();

        await LoadHeaderAsync(id.Value);

        var data = await _api.GetAsync<List<ReportCardSummaryDto>>($"api/academic/student/{id}/report-cards");
        return View(data ?? []);
    }

    public async Task<IActionResult> Comments(int? studentId)
    {
        var id = await ResolveIdAsync(studentId);
        if (id is null) return Forbid();

        await LoadHeaderAsync(id.Value);

        var data = await _api.GetAsync<List<TeacherCommentSummaryDto>>($"api/academic/student/{id}/comments");
        return View(data ?? []);
    }

    public async Task<IActionResult> LearningSupport(int? studentId)
    {
        var id = await ResolveIdAsync(studentId);
        if (id is null) return Forbid();

        await LoadHeaderAsync(id.Value);

        var data = await _api.GetAsync<List<LearningSupportUpdateDto>>($"api/wellness/student/{id}/support");
        var vms = (data ?? []).Select(d => new LearningSupportUpdate
        {
            UpdateID = d.UpdateID,
            Title = d.Title,
            Category = d.CategoryID,
            Update = d.Update,
            SupportStaff = d.SupportStaff,
            DatePosted = d.DatePosted
        }).ToList();
        return View(vms);
    }

    public async Task<IActionResult> Teachers(int? studentId)
    {
        var id = await ResolveIdAsync(studentId);
        if (id is null) return Forbid();

        await LoadHeaderAsync(id.Value);

        var data = await _api.GetAsync<List<TeacherSummaryDto>>($"api/academic/student/{id}/teachers");
        return View(data ?? []);
    }

    // ------------------------------------------------------------
    // CREATE ASSESSMENT (HOD / Teacher / Admin)
    // ------------------------------------------------------------
    [HttpGet]
    [Authorize(Roles = "Admin,Teacher,HeadOfDepartment")]
    public async Task<IActionResult> CreateAssessment(int? studentId)
    {
        await PopulateAssessmentDropdownsAsync();
        return View(new CreateAssessmentDto
        {
            AssessmentDate = DateOnly.FromDateTime(DateTime.Today)
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,Teacher,HeadOfDepartment")]
    public async Task<IActionResult> CreateAssessment(CreateAssessmentDto dto)
    {
        if (!ModelState.IsValid)
        {
            await PopulateAssessmentDropdownsAsync();
            return View(dto);
        }

        try
        {
            await _api.PostAsync<CreateAssessmentDto, AssessmentDto>("api/academic/assessments", dto);
            TempData["Success"] = "Assessment created.";
            return RedirectToAction(nameof(Assessments));
        }
        catch (HttpRequestException)
        {
            ModelState.AddModelError("", "Could not create assessment. Please check the details and try again.");
            await PopulateAssessmentDropdownsAsync();
            return View(dto);
        }
    }

    private async Task PopulateAssessmentDropdownsAsync()
    {
        ViewBag.Grades = await _api.GetAsync<List<GradeDto>>("api/academic/grades") ?? [];
        ViewBag.Subjects = await _api.GetAsync<List<SubjectDto>>("api/academic/subjects") ?? [];
        ViewBag.AssessmentTypes = await _api.GetAsync<List<AssessmentTypeDto>>("api/academic/assessment-types") ?? [];
    }

    // ------------------------------------------------------------
    // MARK ENTRY
    // ------------------------------------------------------------
    [Authorize(Roles = "Teacher,Admin,HeadOfDepartment")]
    public async Task<IActionResult> EnterMarks(int assessmentId)
    {
        if (assessmentId <= 0)
        {
            TempData["Error"] = "Invalid assessment ID.";
            return RedirectToAction(nameof(Assessments));
        }

        try
        {
            var data = await _api.GetAsync<System.Text.Json.JsonElement>($"api/academic/assessments/{assessmentId}/mark-entry");
            ViewBag.AssessmentID = assessmentId;
            ViewBag.Data = data;
            return View();
        }
        catch (HttpRequestException ex)
        {
            _logger.LogWarning(ex, "Assessment {Id} not found for mark entry", assessmentId);
            TempData["Error"] = $"Assessment with ID {assessmentId} was not found.";
            return RedirectToAction(nameof(Assessments));
        }
    }

    [HttpPost]
    [Authorize(Roles = "Teacher,Admin,HeadOfDepartment")]
    public async Task<IActionResult> SaveMarks(int assessmentId, [FromForm] string marksJson)
    {
        if (string.IsNullOrWhiteSpace(marksJson))
            return Json(new { success = false, error = "No marks provided." });

        try
        {
            var marks = System.Text.Json.JsonSerializer.Deserialize<List<MarkEntryItemDto>>(marksJson);
            if (marks is null || marks.Count == 0)
                return Json(new { success = false, error = "No marks provided." });

            var payload = new MarkEntryRequestDto { Marks = marks };
            await _api.PostAsync<MarkEntryRequestDto, object>($"api/academic/assessments/{assessmentId}/marks", payload);
            return Json(new { success = true });
        }
        catch (System.Text.Json.JsonException)
        {
            return Json(new { success = false, error = "Malformed marks payload." });
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Save marks for assessment {Id} failed", assessmentId);
            return Json(new { success = false, error = "Could not save marks. Please try again." });
        }
    }
}