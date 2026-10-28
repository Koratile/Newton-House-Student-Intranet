#nullable disable
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NewtonHouse.Core.Clients;
using NewtonHouse.Core.Dtos.Academic;
using NewtonHouse.Core.Dtos.People;
using NewtonHouse.Core.Models;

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
        var staff = await _api.GetAsync<List<StaffDto>>("api/people/staff");
        var subjects = await _api.GetAsync<List<SubjectDto>>("api/academic/subjects");
        var grades = await _api.GetAsync<List<GradeDto>>("api/academic/grades");

        ViewBag.Staff = staff ?? [];
        ViewBag.Subjects = subjects ?? [];
        ViewBag.Grades = grades ?? [];

        return View();
    }

    // ------------------------------------------------------------
    // GET /Admin/Students — list
    // ------------------------------------------------------------
    [HttpGet]
    public async Task<IActionResult> Students()
    {
        var students = await _api.GetAsync<List<StudentDto>>("api/people/students");
        return View(students ?? []);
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
    // POST /Admin/AssignSubjectsToStudent
    // ------------------------------------------------------------
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> AssignSubjectsToStudent(int studentId, List<int> subjectIds)
    {
        if (subjectIds is null || subjectIds.Count == 0)
        {
            TempData["Error"] = "Please select at least one subject.";
            return RedirectToAction(nameof(Index));
        }

        try
        {
            var payload = new
            {
                studentID = studentId,
                subjectIDs = subjectIds
            };
            await _api.PostAsync<object, object>("api/admin/allocations/subjects", payload);
            TempData["Success"] = "Subjects assigned.";
        }
        catch (HttpRequestException)
        {
            TempData["Error"] = "Could not assign subjects. Please try again.";
        }
        return RedirectToAction(nameof(Index));
    }

    // ------------------------------------------------------------
    // GET /Admin/CreateStudent — form
    // ------------------------------------------------------------
    [HttpGet]
    public async Task<IActionResult> CreateStudent()
    {
        await PopulateDropdownsAsync();
        return View(new CreateStudentDto
        {
            EnrolmentDate = DateOnly.FromDateTime(DateTime.Today)
        });
    }

    // ------------------------------------------------------------
    // POST /Admin/CreateStudent
    // ------------------------------------------------------------
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateStudent(CreateStudentDto dto)
    {
        if (!ModelState.IsValid)
        {
            await PopulateDropdownsAsync();
            return View(dto);
        }

        try
        {
            await _api.PostAsync<CreateStudentDto, object>("api/admin/students", dto);
            TempData["Success"] = "Student created successfully.";
            return RedirectToAction("Students", "People");
        }
        catch (HttpRequestException)
        {
            ModelState.AddModelError("", "Could not create student. Please check the details and try again.");
            await PopulateDropdownsAsync();
            return View(dto);
        }
    }

    private async Task PopulateDropdownsAsync()
    {
        var subjects = await _api.GetAsync<List<SubjectDto>>("api/academic/subjects");
        var grades = await _api.GetAsync<List<GradeDto>>("api/academic/grades");

        ViewBag.Subjects = subjects ?? [];
        ViewBag.Grades = grades ?? [];
    }
}