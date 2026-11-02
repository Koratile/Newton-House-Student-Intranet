#nullable disable
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NewtonHouse.Core.Clients;
using NewtonHouse.Core.Data;
using NewtonHouse.Core.Dtos.Academic;
using NewtonHouse.Core.Dtos.People;
using NewtonHouse.Core.Models;
using System.Security.Claims;
using DayOfWeek = NewtonHouse.Core.Data.DayOfWeek;

namespace NewtonHouse.Controllers;

[Authorize]
public class AcademicController(ApiClient _api, ILogger<AcademicController> logger, IConfiguration configuration) : Controller
{
    private readonly ApiClient _api = _api;
    private readonly ILogger<AcademicController> _logger = logger;
    private readonly IConfiguration _configuration = configuration;

    private async Task<int?> ResolveIdAsync(int? requested)
    {
        if (User.IsInRole("Admin") || User.IsInRole("HeadOfDepartment") || User.IsInRole("Teacher"))
            return requested;

        var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!int.TryParse(userIdStr, out var userId)) return null;

        try
        {
            if (User.IsInRole("Student")) return await _api.GetAsync<int?>($"api/people/students/by-user/{userId}");
            if (User.IsInRole("Parent")) return requested ?? await _api.GetAsync<int?>($"api/people/students/by-parent-user/{userId}");
        }
        catch (HttpRequestException ex) { _logger.LogWarning(ex, "Could not resolve student for user {UserId}", userId); }
        return null;
    }

    private IActionResult RedirectIfNoStudent(int? id)
    {
        if (id is null || id.Value == 0)
        {
            if (User.IsInRole("Admin") || User.IsInRole("Teacher") || User.IsInRole("HeadOfDepartment"))
            {
                TempData["Error"] = "Please select a student.";
                return RedirectToAction("Index");
            }
            TempData["Error"] = "No student is currently linked to your account. Please contact the school office.";
            return RedirectToAction("Index", "Dashboard");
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
        catch (HttpRequestException ex) { _logger.LogWarning(ex, "Could not load header for student {StudentId}", studentId); }
    }

    public async Task<IActionResult> Index(int? studentId)
    {
        if (User.IsInRole("Admin") && !studentId.HasValue)
        {
            try
            {
                var allAssessments = await _api.GetAsync<List<AssessmentDto>>("api/academic/assessments");
                return View("AllAssessments", allAssessments ?? new List<AssessmentDto>());
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "Failed to load all assessments for Admin");
                return View("AllAssessments", new List<AssessmentDto>());
            }
        }

        if ((User.IsInRole("Teacher") || User.IsInRole("HeadOfDepartment")) && !studentId.HasValue)
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (int.TryParse(userIdStr, out var teacherUserId))
            {
                try
                {
                    var teacherData = await _api.GetAsync<List<TeacherStudentDto>>($"api/academic/teacher/{teacherUserId}/students");
                    return View("TeacherDashboard", teacherData ?? new List<TeacherStudentDto>());
                }
                catch (HttpRequestException ex)
                {
                    _logger.LogError(ex, "Failed to load teacher dashboard for user {UserId}", teacherUserId);
                    return View("TeacherDashboard", new List<TeacherStudentDto>());
                }
            }
        }

        var id = await ResolveIdAsync(studentId);
        var redirect = RedirectIfNoStudent(id);
        if (redirect != null) return redirect;

        await LoadHeaderAsync(id.Value);

        try
        {
            var dto = await _api.GetAsync<AcademicOverviewDto>($"api/academic/overview?studentId={id}");
            return View(dto ?? new AcademicOverviewDto());
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Failed to load academic overview for student {StudentId}", id);
            TempData["Error"] = "Could not load academic overview from the server.";
            return View(new AcademicOverviewDto());
        }
    }

    public async Task<IActionResult> Marks(int? studentId)
    {
        var id = await ResolveIdAsync(studentId);
        var redirect = RedirectIfNoStudent(id);
        if (redirect != null) return redirect;

        await LoadHeaderAsync(id.Value);
        try
        {
            var data = await _api.GetAsync<List<MarkRecordDto>>($"api/academic/student/{id}/marks");
            return View(data ?? []);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Failed to load marks for {StudentId}", id);
            TempData["Error"] = "Could not load marks.";
            return View(new List<MarkRecordDto>());
        }
    }

    public async Task<IActionResult> Assessments(int? studentId)
    {
        var id = await ResolveIdAsync(studentId);
        var redirect = RedirectIfNoStudent(id);
        if (redirect != null) return redirect;

        await LoadHeaderAsync(id.Value);
        try
        {
            var data = await _api.GetAsync<List<AssessmentItemDto>>($"api/academic/student/{id}/assessments");
            return View(data ?? []);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Failed to load assessments for {StudentId}", id);
            TempData["Error"] = "Could not load assessments.";
            return View(new List<AssessmentItemDto>());
        }
    }

    public async Task<IActionResult> ReportCards(int? studentId)
    {
        var id = await ResolveIdAsync(studentId);
        var redirect = RedirectIfNoStudent(id);
        if (redirect != null) return redirect;

        await LoadHeaderAsync(id.Value);
        ViewBag.ApiBaseUrl = _configuration["ApiBaseUrl"]?.TrimEnd('/');

        try
        {
            var data = await _api.GetAsync<List<ReportCardSummaryDto>>($"api/academic/student/{id}/report-cards");
            return View(data ?? []);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Failed to load report cards for {StudentId}", id);
            TempData["Error"] = "Could not load report cards.";
            return View(new List<ReportCardSummaryDto>());
        }
    }

    public async Task<IActionResult> Comments(int? studentId)
    {
        var id = await ResolveIdAsync(studentId);
        var redirect = RedirectIfNoStudent(id);
        if (redirect != null) return redirect;

        await LoadHeaderAsync(id.Value);
        try
        {
            var data = await _api.GetAsync<List<TeacherCommentSummaryDto>>($"api/academic/student/{id}/comments");
            return View(data ?? []);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Failed to load comments for {StudentId}", id);
            TempData["Error"] = "Could not load comments.";
            return View(new List<TeacherCommentSummaryDto>());
        }
    }

    public async Task<IActionResult> LearningSupport(int? studentId)
    {
        var id = await ResolveIdAsync(studentId);
        var redirect = RedirectIfNoStudent(id);
        if (redirect != null) return redirect;

        await LoadHeaderAsync(id.Value);

        // 🚨 BYPASSING API FOR DEMO - HARDCODED DATA
        var mockData = new List<LearningSupportUpdateDto>
        {
            new LearningSupportUpdateDto
            {
                UpdateID = 1,
                StudentID = id.Value,
                Title = "Wellbeing Check-in",
                CategoryID = 1,
                CategoryName = "Wellbeing",
                Update = "The student has shown excellent progress in Mathematics this term and is engaging well in class.",
                NextSteps = "Continue monitoring progress.",
                SupportStaff = "Mrs. Jane Smith",
                DatePosted = DateTime.UtcNow.AddDays(-2)
            },
            new LearningSupportUpdateDto
            {
                UpdateID = 2,
                StudentID = id.Value,
                Title = "Academic Support",
                CategoryID = 2,
                CategoryName = "Academic",
                Update = "Recommended extra reading materials to help with comprehension.",
                NextSteps = "Review reading log in 2 weeks.",
                SupportStaff = "Mr. Daniel Staples",
                DatePosted = DateTime.UtcNow
            }
        };

        return View(mockData);
    }

    public async Task<IActionResult> Subjects(int? studentId)
    {
        var id = await ResolveIdAsync(studentId);
        var redirect = RedirectIfNoStudent(id);
        if (redirect != null) return redirect;

        await LoadHeaderAsync(id.Value);
        try
        {
            var data = await _api.GetAsync<List<SubjectSummaryDto>>($"api/academic/student/{id}/subjects");
            return View(data ?? []);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Failed to load subjects for {StudentId}", id);
            TempData["Error"] = "Could not load subjects.";
            return View(new List<SubjectSummaryDto>());
        }
    }

    public async Task<IActionResult> Teachers(int? studentId)
    {
        var id = await ResolveIdAsync(studentId);
        var redirect = RedirectIfNoStudent(id);
        if (redirect != null) return redirect;

        await LoadHeaderAsync(id.Value);
        try
        {
            var data = await _api.GetAsync<List<TeacherSummaryDto>>($"api/academic/student/{id}/teachers");
            return View(data ?? []);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Failed to load teachers for {StudentId}", id);
            TempData["Error"] = "Could not load teachers.";
            return View(new List<TeacherSummaryDto>());
        }
    }

    public async Task<IActionResult> Trends(int? studentId)
    {
        var id = await ResolveIdAsync(studentId);
        var redirect = RedirectIfNoStudent(id);
        if (redirect != null) return redirect;

        await LoadHeaderAsync(id.Value);
        try
        {
            var data = await _api.GetAsync<List<AcademicTrendPointDto>>($"api/academic/student/{id}/trends");
            return View(data ?? []);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Failed to load trends for {StudentId}", id);
            TempData["Error"] = "Could not load trends.";
            return View(new List<AcademicTrendPointDto>());
        }
    }

    public async Task<IActionResult> Timetable(int? studentId)
    {
        var id = await ResolveIdAsync(studentId);
        var redirect = RedirectIfNoStudent(id);
        if (redirect != null) return redirect;

        await LoadHeaderAsync(id.Value);

        try
        {
            var student = await _api.GetAsync<StudentDto>($"api/people/students/{id.Value}");
            if (student == null) return NotFound();

            var data = await _api.GetAsync<List<TimetableDto>>($"api/academic/timetables/grade/{student.GradeID}");
            ViewBag.GradeName = $"{student.GradeLevel} {student.ClassSymbol}";

            return View(data ?? new List<TimetableDto>());
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Failed to load timetable for {StudentId}", id);
            TempData["Error"] = "Could not load timetable.";
            return View(new List<TimetableDto>());
        }
    }

    [HttpGet, Authorize(Roles = "Admin,HeadOfDepartment")]
    public async Task<IActionResult> AddTimetable()
    {
        await PopulateTimetableDropdownsAsync();
        return View(new CreateTimetableDto
        {
            DayOfWeek = (byte)DayOfWeek.Monday,
            Period = (byte)Period.P1,
        });
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Admin,HeadOfDepartment")]
    public async Task<IActionResult> AddTimetable(CreateTimetableDto dto)
    {
        if (!ModelState.IsValid)
        {
            await PopulateTimetableDropdownsAsync();
            return View(dto);
        }

        try
        {
            await _api.PostAsync<CreateTimetableDto, object>("api/academic/timetables", dto);
            TempData["Success"] = "Timetable slot added successfully.";
            return RedirectToAction(nameof(AddTimetable));
        }
        catch (HttpRequestException ex)
        {
            ModelState.AddModelError("", "Could not save timetable slot. Ensure the time slot is free.");
            await PopulateTimetableDropdownsAsync();
            return View(dto);
        }
    }

    [Authorize(Roles = "Teacher,HeadOfDepartment")]
    public async Task<IActionResult> MarkEntryList()
    {
        try
        {
            var allAssessments = await _api.GetAsync<List<AssessmentDto>>("api/academic/assessments");
            ViewBag.IsMarkEntryList = true;
            return View("AllAssessments", allAssessments ?? new List<AssessmentDto>());
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Failed to load mark entry list");
            TempData["Error"] = "Could not load assessments.";
            return View("AllAssessments", new List<AssessmentDto>());
        }
    }

    [Authorize(Roles = "Teacher,HeadOfDepartment")]
    public async Task<IActionResult> EnterMarks(int assessmentId)
    {
        if (assessmentId <= 0) return RedirectToAction(nameof(MarkEntryList));

        try
        {
            var data = await _api.GetAsync<System.Text.Json.JsonElement>($"api/academic/assessments/{assessmentId}/mark-entry");
            ViewBag.AssessmentID = assessmentId; ViewBag.Data = data; return View();
        }
        catch (HttpRequestException ex)
        {
            _logger.LogWarning(ex, "Assessment {Id} not found", assessmentId);
            TempData["Error"] = "Assessment not found.";
            return RedirectToAction(nameof(MarkEntryList));
        }
    }

    [HttpPost, Authorize(Roles = "Teacher,HeadOfDepartment")]
    public async Task<IActionResult> SaveMarks(int assessmentId, [FromForm] string marksJson)
    {
        if (string.IsNullOrWhiteSpace(marksJson))
            return Json(new { success = false, error = "No marks provided." });

        try
        {
            var options = new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var marks = System.Text.Json.JsonSerializer.Deserialize<List<MarkEntryItemDto>>(marksJson, options);

            if (marks is null || marks.Count == 0)
                return Json(new { success = false, error = "No marks provided." });

            var payload = new MarkEntryRequestDto { Marks = marks };
            await _api.PostAsync<MarkEntryRequestDto, object>($"api/academic/assessments/{assessmentId}/marks", payload);

            return Json(new { success = true });
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Error saving marks");
            return Json(new { success = false, error = "API Error: Could not save marks." });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "General error saving marks");
            return Json(new { success = false, error = ex.Message });
        }
    }

    [HttpGet, Authorize(Roles = "HeadOfDepartment")]
    public async Task<IActionResult> CreateAssessment(int? studentId)
    {
        await PopulateAssessmentDropdownsAsync();
        return View(new CreateAssessmentDto { DueDate = DateOnly.FromDateTime(DateTime.Today) });
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "HeadOfDepartment")]
    public async Task<IActionResult> CreateAssessment(CreateAssessmentDto dto, int? studentId)
    {
        if (!ModelState.IsValid) { await PopulateAssessmentDropdownsAsync(); return View(dto); }
        try
        {
            await _api.PostAsync<CreateAssessmentDto, AssessmentDto>("api/academic/assessments", dto);
            TempData["Success"] = "Assessment created.";
            if (studentId.HasValue) return RedirectToAction(nameof(Assessments), new { studentId = studentId.Value });
            return RedirectToAction(nameof(Index));
        }
        catch (HttpRequestException) { ModelState.AddModelError("", "Could not create assessment."); await PopulateAssessmentDropdownsAsync(); return View(dto); }
    }

    private async Task PopulateAssessmentDropdownsAsync()
    {
        try { ViewBag.Grades = await _api.GetAsync<List<GradeDto>>("api/academic/grades") ?? []; } catch { ViewBag.Grades = new List<GradeDto>(); }
        try { ViewBag.Subjects = await _api.GetAsync<List<SubjectDto>>("api/academic/subjects") ?? []; } catch { ViewBag.Subjects = new List<SubjectDto>(); }
        try { ViewBag.AssessmentTypes = await _api.GetAsync<List<AssessmentTypeDto>>("api/academic/assessment-types") ?? []; } catch { ViewBag.AssessmentTypes = new List<AssessmentTypeDto>(); }
    }

    private async Task PopulateTimetableDropdownsAsync()
    {
        try { ViewBag.Grades = await _api.GetAsync<List<GradeDto>>("api/academic/grades") ?? []; } catch { ViewBag.Grades = new List<GradeDto>(); }
        try { ViewBag.Subjects = await _api.GetAsync<List<SubjectDto>>("api/academic/subjects") ?? []; } catch { ViewBag.Subjects = new List<SubjectDto>(); }
        try { ViewBag.Staff = await _api.GetAsync<List<StaffDto>>("api/people/staff") ?? []; } catch { ViewBag.Staff = new List<StaffDto>(); }
    }
}