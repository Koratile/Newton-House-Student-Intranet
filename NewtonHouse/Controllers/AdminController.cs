#nullable disable
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NewtonHouse.Core.Clients;
using NewtonHouse.Core.Dtos.Academic;
using NewtonHouse.Core.Dtos.People;
using System.Security.Claims;

namespace NewtonHouse.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController(ApiClient _api, ILogger<AdminController> logger) : Controller
{
    private readonly ApiClient _api = _api;
    private readonly ILogger<AdminController> _logger = logger;

    // ------------------------------------------------------------
    // GET /Admin — Admin Tools Dashboard
    // ------------------------------------------------------------
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        try
        {
            var staff = await _api.GetAsync<List<StaffDto>>("api/people/staff");
            var subjects = await _api.GetAsync<List<SubjectDto>>("api/academic/subjects");
            var grades = await _api.GetAsync<List<GradeDto>>("api/academic/grades");

            ViewBag.Staff = staff ?? [];
            ViewBag.Subjects = subjects ?? [];
            ViewBag.Grades = grades ?? [];
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Could not load Admin dashboard data");
            ViewBag.Staff = new List<StaffDto>();
            ViewBag.Subjects = new List<SubjectDto>();
            ViewBag.Grades = new List<GradeDto>();
            TempData["Error"] = "Could not load some dashboard data. Please try again.";
        }

        return View();
    }

    // ------------------------------------------------------------
    // GET /Admin/CreateStudent — Enrol Wizard
    // ------------------------------------------------------------
    [HttpGet]
    public async Task<IActionResult> CreateStudent()
    {
        var grades = await _api.GetAsync<List<GradeDto>>("api/academic/grades");
        ViewBag.Grades = grades ?? new List<GradeDto>();

        return View(new CreateStudentWithParentDto
        {
            EnrolmentDate = DateOnly.FromDateTime(DateTime.Today)
        });
    }

    // ------------------------------------------------------------
    // POST /Admin/EnrolWizard
    // ------------------------------------------------------------
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> EnrolWizard(CreateStudentWithParentDto dto)
    {
        if (!ModelState.IsValid)
        {
            var grades = await _api.GetAsync<List<GradeDto>>("api/academic/grades");
            ViewBag.Grades = grades ?? new List<GradeDto>();
            return View("CreateStudent", dto);
        }

        try
        {
            await _api.PostAsync<CreateStudentWithParentDto, object>("api/admin/students/with-parent", dto);
            TempData["Success"] = "Student successfully enrolled!";
            return RedirectToAction("Students", "People");
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Enrolment failed for {StudentName}", dto.Firstname);
            ModelState.AddModelError("", "Could not enrol student. Check the details and try again.");

            var grades = await _api.GetAsync<List<GradeDto>>("api/academic/grades");
            ViewBag.Grades = grades ?? new List<GradeDto>();
            return View("CreateStudent", dto);
        }
    }

    // ------------------------------------------------------------
    // GET /Admin/Staff — List all staff
    // ------------------------------------------------------------
    [HttpGet]
    public async Task<IActionResult> Staff()
    {
        try
        {
            var staffList = await _api.GetAsync<List<StaffDto>>("api/people/staff");
            return View(staffList ?? new List<StaffDto>());
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Could not load staff list");
            TempData["Error"] = "Could not load staff list.";
            return View(new List<StaffDto>());
        }
    }

    // ------------------------------------------------------------
    // POST /Admin/AssignClassTeacher
    // ------------------------------------------------------------
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> AssignClassTeacher(int staffId, int gradeId)
    {
        try
        {
            var payload = new { staffID = staffId, gradeID = gradeId };
            await _api.PostAsync<object, object>("api/admin/allocations/class-teacher", payload);
            TempData["Success"] = "Class teacher assigned.";
        }
        catch (HttpRequestException)
        {
            TempData["Error"] = "Could not assign class teacher. Please try again.";
        }
        return RedirectToAction(nameof(Index));
    }

    // ------------------------------------------------------------
    // POST /Admin/AllocateTeacher
    // ------------------------------------------------------------
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> AllocateTeacher(int staffId, int subjectId, int gradeId, bool isHod)
    {
        try
        {
            var payload = new
            {
                staffID = staffId,
                subjectID = subjectId,
                gradeID = gradeId,
                isHOD = isHod
            };
            await _api.PostAsync<object, object>("api/admin/allocations/teacher", payload);
            TempData["Success"] = "Teacher allocated.";
        }
        catch (HttpRequestException)
        {
            TempData["Error"] = "Could not allocate teacher. Please try again.";
        }
        return RedirectToAction(nameof(Index));
    }

    // ------------------------------------------------------------
    // GET /Admin/GetParentByStudentNumber — Called by JS Fetch
    // ------------------------------------------------------------
    [HttpGet]
    public async Task<IActionResult> GetParentByStudentNumber(string studentNumber)
    {
        try
        {
            var parentData = await _api.GetAsync<object>($"api/people/students/by-number/{studentNumber}/parent");
            return Json(new { success = true, data = parentData });
        }
        catch (HttpRequestException)
        {
            return Json(new { success = false, message = "Could not find parent for this student." });
        }//catch    
    }
}