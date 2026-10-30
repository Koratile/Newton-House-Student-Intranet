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

    // ... (Keep Index, Forms, AssignClassTeacher, AllocateTeacher)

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
        // 1. Handle validation errors from the ModelState
        if (!ModelState.IsValid)
        {
            var grades = await _api.GetAsync<List<GradeDto>>("api/academic/grades");
            ViewBag.Grades = grades ?? new List<GradeDto>();
            return View("CreateStudent", dto);
        }

        try
        {
            // 2. Post to the API
            await _api.PostAsync<CreateStudentWithParentDto, object>("api/admin/students/with-parent", dto);

            TempData["Success"] = "Student successfully enrolled!";
            return RedirectToAction("Students", "People");
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Enrolment failed for {StudentName}", dto.Firstname);

            // 3. If the API rejects it (e.g., email already exists), reload the page with the error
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

}