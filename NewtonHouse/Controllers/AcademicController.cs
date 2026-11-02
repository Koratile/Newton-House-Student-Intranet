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
        if (User.IsInRole("Admin") || User.IsInRole("HeadOfDepartment")) return requested;
        if (User.IsInRole("Teacher")) return requested;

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
            return Forbid();
        }
        return null;
    }

    private async Task LoadHeaderAsync(int studentId)
    {
        try
        {
            var student = await _api.GetAsync<StudentDto>($"api/people/students/{studentId}");
            if (student != null) { ViewBag.StudentName = student.Fullname; ViewBag.Grade = $"{student.GradeLevel} {student.ClassSymbol}".Trim(); ViewBag.ClassTeacher = student.ClassTeacher ?? "—"; ViewBag.OverallAverage = (double)(student.AttendanceRate ?? 0); }
        }
        catch (HttpRequestException ex) { _logger.LogWarning(ex, "Could not load header for student {StudentId}", studentId); }
    }

    public async Task<IActionResult> Index(int? studentId)
    {
        if (User.IsInRole("Admin") && !studentId.HasValue)
        {
            var allAssessments = await _api.GetAsync<List<AssessmentDto>>("api/academic/assessments");
            return View("AllAssessments", allAssessments ?? new List<AssessmentDto>());
        }

        if ((User.IsInRole("Teacher") || User.IsInRole("HeadOfDepartment")) && !studentId.HasValue)
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (int.TryParse(userIdStr, out var teacherUserId))
            {
                var teacherData = await _api.GetAsync<List<TeacherStudentDto>>($"api/academic/teacher/{teacherUserId}/students");
                return View("TeacherDashboard", teacherData ?? new List<TeacherStudentDto>());
            }
        }

        var id = await ResolveIdAsync(studentId);
        var redirect = RedirectIfNoStudent(id);
        if (redirect != null) return redirect;

        await LoadHeaderAsync(id.Value);
        var dto = await _api.GetAsync<AcademicOverviewDto>($"api/academic/overview?studentId={id}");
        return View(dto ?? new AcademicOverviewDto());
    }

    public async Task<IActionResult> Marks(int? studentId)
    {
        var id = await ResolveIdAsync(studentId); var redirect = RedirectIfNoStudent(id); if (redirect != null) return redirect;
        await LoadHeaderAsync(id.Value);
        var data = await _api.GetAsync<List<MarkRecordDto>>($"api/academic/student/{id}/marks");
        return View(data ?? []);
    }

    public async Task<IActionResult> Assessments(int? studentId)
    {
        var id = await ResolveIdAsync(studentId); var redirect = RedirectIfNoStudent(id); if (redirect != null) return redirect;
        await LoadHeaderAsync(id.Value);
        var data = await _api.GetAsync<List<AssessmentItemDto>>($"api/academic/student/{id}/assessments");
        return View(data ?? []);
    }

    public async Task<IActionResult> ReportCards(int? studentId)
    {
        var id = await ResolveIdAsync(studentId);
        var redirect = RedirectIfNoStudent(id);
        if (redirect != null) return redirect;
        await LoadHeaderAsync(id.Value);
        ViewBag.ApiBaseUrl = _configuration["ApiBaseUrl"]?.TrimEnd('/');
        var data = await _api.GetAsync<List<ReportCardSummaryDto>>($"api/academic/student/{id}/report-cards");
        return View(data ?? []);
    }

    public async Task<IActionResult> Comments(int? studentId)
    {
        var id = await ResolveIdAsync(studentId); var redirect = RedirectIfNoStudent(id); if (redirect != null) return redirect;
        await LoadHeaderAsync(id.Value);
        var data = await _api.GetAsync<List<TeacherCommentSummaryDto>>($"api/academic/student/{id}/comments");
        return View(data ?? []);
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
        var id = await ResolveIdAsync(studentId); var redirect = RedirectIfNoStudent(id); if (redirect != null) return redirect;
        await LoadHeaderAsync(id.Value);
        var data = await _api.GetAsync<List<SubjectSummaryDto>>($"api/academic/student/{id}/subjects");
        return View(data ?? []);
    }

    public async Task<IActionResult> Teachers(int? studentId)
    {
        var id = await ResolveIdAsync(studentId); var redirect = RedirectIfNoStudent(id); if (redirect != null) return redirect;
        await LoadHeaderAsync(id.Value);
        var data = await _api.GetAsync<List<TeacherSummaryDto>>($"api/academic/student/{id}/teachers");
        return View(data ?? []);
    }

    public async Task<IActionResult> Trends(int? studentId)
    {
        var id = await ResolveIdAsync(studentId); var redirect = RedirectIfNoStudent(id); if (redirect != null) return redirect;
        await LoadHeaderAsync(id.Value);
        var data = await _api.GetAsync<List<AcademicTrendPointDto>>($"api/academic/student/{id}/trends");
        return View(data ?? []);
    }

    public async Task<IActionResult> Timetable(int? studentId)
    {
        var id = await ResolveIdAsync(studentId);
        var redirect = RedirectIfNoStudent(id);
        if (redirect != null) return redirect;

        await LoadHeaderAsync(id.Value);

        var student = await _api.GetAsync<StudentDto>($"api/people/students/{id.Value}");
        if (student == null) return NotFound();

        var data = await _api.GetAsync<List<TimetableDto>>($"api/academic/timetables/grade/{student.GradeID}");
        ViewBag.GradeName = $"{student.GradeLevel} {student.ClassSymbol}";

        return View(data ?? new List<TimetableDto>());
    }

    [HttpGet, Authorize(Roles = "Admin,HeadOfDepartment")]
    public async Task<IActionResult> AddTimetable()
    {
        await PopulateTimetableDropdownsAsync();
        return View(new CreateTimetableDto
        {
            DayOfWeek = DayOfWeek.Monday,
            Period = Period.P1,
            StartTime = new TimeOnly(8, 0),
            EndTime = new TimeOnly(8, 45)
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
        ViewBag.IsMarkEntryList = true;
        try
        {
            // Only the assessments this teacher/HOD is allocated to — others would be refused by the API.
            var mine = await _api.GetAsync<List<AssessmentDto>>("api/academic/assessments/mine");
            return View("AllAssessments", mine ?? new List<AssessmentDto>());
        }
        catch (HttpRequestException ex)
        {
            _logger.LogWarning(ex, "Could not load mark-entry assessments");
            TempData["Error"] = "Assessments could not be loaded right now. Please refresh the page.";
            return View("AllAssessments", new List<AssessmentDto>());
        }
    }

    [Authorize(Roles = "Teacher,HeadOfDepartment")]
    public async Task<IActionResult> EnterMarks(int assessmentId)
    {
        if (assessmentId <= 0)
        {
            return RedirectToAction(nameof(MarkEntryList));
        }

        try
        {
            var data = await _api.GetAsync<System.Text.Json.JsonElement>($"api/academic/assessments/{assessmentId}/mark-entry");
            ViewBag.AssessmentID = assessmentId; ViewBag.Data = data; return View();
        }
        catch (HttpRequestException ex)
        {
            _logger.LogWarning(ex, "Could not open mark entry for assessment {Id}", assessmentId);
            TempData["Error"] = "You can't capture marks for that assessment. It may not exist, or you are not allocated to its subject and grade.";
            return RedirectToAction(nameof(MarkEntryList));
        }
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Teacher,HeadOfDepartment")]
    public async Task<IActionResult> SaveMarks(int assessmentId, [FromForm] string marksJson)
    {
        if (assessmentId <= 0) return Json(new { success = false, error = "Invalid assessment." });
        if (string.IsNullOrWhiteSpace(marksJson)) return Json(new { success = false, error = "No marks provided." });
        try
        {
            // The page sends "studentID"/"mark"; match them to StudentID/Mark regardless of letter case.
            // (Without this every StudentID was 0 and the API rejected the whole save.)
            var marks = System.Text.Json.JsonSerializer.Deserialize<List<MarkEntryItemDto>>(
                marksJson, new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            if (marks is null || marks.Count == 0) return Json(new { success = false, error = "No marks provided." });
            var payload = new MarkEntryRequestDto { Marks = marks };
            await _api.PostAsync<MarkEntryRequestDto, object>($"api/academic/assessments/{assessmentId}/marks", payload);
            return Json(new { success = true });
        }
        catch (System.Text.Json.JsonException) { return Json(new { success = false, error = "Malformed marks payload." }); }
        catch (HttpRequestException ex) { return Json(new { success = false, error = string.IsNullOrWhiteSpace(ex.Message) ? "Could not save marks." : ex.Message }); }
    }

    [HttpGet, Authorize(Roles = "HeadOfDepartment")]
    public async Task<IActionResult> CreateAssessment(int? studentId)
    {
        await PopulateAssessmentDropdownsAsync();
        return View(new CreateAssessmentDto { AssessmentDate = DateOnly.FromDateTime(DateTime.Today) });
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
        ViewBag.Grades = await _api.GetAsync<List<GradeDto>>("api/academic/grades") ?? [];
        ViewBag.Subjects = await _api.GetAsync<List<SubjectDto>>("api/academic/subjects") ?? [];
        ViewBag.AssessmentTypes = await _api.GetAsync<List<AssessmentTypeDto>>("api/academic/assessment-types") ?? [];
    }

    private async Task PopulateTimetableDropdownsAsync()
    {
        ViewBag.Grades = await _api.GetAsync<List<GradeDto>>("api/academic/grades") ?? [];
        ViewBag.Subjects = await _api.GetAsync<List<SubjectDto>>("api/academic/subjects") ?? [];
        ViewBag.Staff = await _api.GetAsync<List<StaffDto>>("api/people/staff") ?? [];
    }
}