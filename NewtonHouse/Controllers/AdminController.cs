#nullable disable
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NewtonHouse.Core.Clients;
using NewtonHouse.Core.Dtos.Academic;
using NewtonHouse.Core.Dtos.Admin;
using NewtonHouse.Core.Dtos.People;

namespace NewtonHouse.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController(ApiClient _api) : Controller
{
    // ------------------------------------------------------------
    // GET /Admin — dashboard for all 4 admin actions
    // ------------------------------------------------------------
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        // Load the dropdown data
        var staff = await _api.GetAsync<List<StaffDto>>("api/people/staff");
        var subjects = await _api.GetAsync<List<SubjectDto>>("api/academic/subjects");
        var grades = await _api.GetAsync<List<GradeDto>>("api/academic/grades");

        ViewBag.Staff = staff ?? new List<StaffDto>();
        ViewBag.Subjects = subjects ?? new List<SubjectDto>();
        ViewBag.Grades = grades ?? new List<GradeDto>();

        return View();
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
        catch (Exception ex)
        {
            TempData["Error"] = "Error: " + ex.Message;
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
        catch (Exception ex)
        {
            TempData["Error"] = "Error: " + ex.Message;
        }
        return RedirectToAction(nameof(Index));
    }

    // ------------------------------------------------------------
    // POST /Admin/AssignSubjectsToStudent
    // ------------------------------------------------------------
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> AssignSubjectsToStudent(int studentId, List<int> subjectIds)
    {
        try
        {
            var payload = new
            {
                studentID = studentId,
                subjectIDs = subjectIds ?? new List<int>()
            };
            await _api.PostAsync<object, object>("api/admin/allocations/subjects", payload);
            TempData["Success"] = "Subjects assigned.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = "Error: " + ex.Message;
        }
        return RedirectToAction(nameof(Index));
    }

    // ------------------------------------------------------------
    // GET /Admin/CreateStudent — form
    // ------------------------------------------------------------
    [HttpGet]
    public async Task<IActionResult> CreateStudent()
    {
        var subjects = await _api.GetAsync<List<SubjectDto>>("api/academic/subjects");
        var grades = await _api.GetAsync<List<GradeDto>>("api/academic/grades");

        ViewBag.Subjects = subjects ?? new List<SubjectDto>();
        ViewBag.Grades = grades ?? new List<GradeDto>();

        return View(new CreateStudentDto());
    }

    // ------------------------------------------------------------
    // POST /Admin/CreateStudent
    // ------------------------------------------------------------
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateStudent(CreateStudentDto dto)
    {
        if (!ModelState.IsValid)
        {
            var subjects = await _api.GetAsync<List<SubjectDto>>("api/academic/subjects");
            var grades = await _api.GetAsync<List<GradeDto>>("api/academic/grades");
            ViewBag.Subjects = subjects ?? new List<SubjectDto>();
            ViewBag.Grades = grades ?? new List<GradeDto>();
            return View(dto);
        }

        try
        {
            await _api.PostAsync<CreateStudentDto, object>("api/admin/students", dto);
            TempData["Success"] = "Student created successfully.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", ex.Message);

            var subjects = await _api.GetAsync<List<SubjectDto>>("api/academic/subjects");
            var grades = await _api.GetAsync<List<GradeDto>>("api/academic/grades");
            ViewBag.Subjects = subjects ?? new List<SubjectDto>();
            ViewBag.Grades = grades ?? new List<GradeDto>();

            return View(dto);
        }
    }
}