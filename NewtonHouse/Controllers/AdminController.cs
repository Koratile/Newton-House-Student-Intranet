 #nullable disable
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NewtonHouse.Core.Clients;
using NewtonHouse.Core.Dtos.Academic;
using NewtonHouse.Core.Dtos.Consent;
using NewtonHouse.Core.Dtos.People;

namespace NewtonHouse.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController(ApiClient _api) : Controller
{
    // ------------------------------------------------------------
    // GET /Admin — Admin Tools Dashboard
    // ------------------------------------------------------------
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var staff = await _api.GetAsync<List<StaffDto>>("api/people/staff");
        var subjects = await _api.GetAsync<List<SubjectDto>>("api/academic/subjects");
        var grades = await _api.GetAsync<List<GradeDto>>("api/academic/grades");

        ViewBag.Staff = staff ?? [];
        ViewBag.Subjects = subjects ?? [];
        ViewBag.Grades = grades ?? [];

        return View();
    }

    // ------------------------------------------------------------
    // GET /Admin/Forms — Manage Consent Form Templates
    // ------------------------------------------------------------
    [HttpGet]
    public IActionResult Forms()
    {
        // We don't need to hit the API here; the ConsentForms are static definitions.
        var forms = ConsentForms.All;
        return View(forms);
    }

    // ------------------------------------------------------------
    // GET /Admin/CreateStudent — Enrol Wizard
    // ------------------------------------------------------------
    [HttpGet]
    public async Task<IActionResult> CreateStudent()
    {
        var grades = await _api.GetAsync<List<GradeDto>>("api/academic/grades");
        ViewBag.Grades = grades ?? new List<GradeDto>();

        return View(new CreateStudentWithParentDto());
    }

    // ------------------------------------------------------------
    // POST /Admin/CreateStudent
    // ------------------------------------------------------------
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateStudent(CreateStudentWithParentDto dto)
    {
        if (!ModelState.IsValid)
        {
            var grades = await _api.GetAsync<List<GradeDto>>("api/academic/grades");
            ViewBag.Grades = grades ?? new List<GradeDto>();
            return View(dto);
        }

        try
        {
            await _api.PostAsync<CreateStudentWithParentDto, object>("api/admin/students/with-parent", dto);
            TempData["Success"] = "Student successfully enrolled!";
            return RedirectToAction("Students", "People");
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", ex.Message);
            var grades = await _api.GetAsync<List<GradeDto>>("api/academic/grades");
            ViewBag.Grades = grades ?? new List<GradeDto>();
            return View(dto);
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
}