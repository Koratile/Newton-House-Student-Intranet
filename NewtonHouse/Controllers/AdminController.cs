#nullable disable
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NewtonHouse.Core.Clients;
using NewtonHouse.Core.Dtos.Academic;
using NewtonHouse.Core.Dtos.People;

namespace NewtonHouse.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController(ApiClient _api, ILogger<AdminController> logger) : Controller
{
    private readonly ApiClient _api = _api;
    private readonly ILogger<AdminController> _logger = logger;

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

    [HttpGet]
    public async Task<IActionResult> CreateStudent()
    {
        try
        {
            var grades = await _api.GetAsync<List<GradeDto>>("api/academic/grades");
            ViewBag.Grades = grades ?? [];
        }
        catch
        {
            ViewBag.Grades = new List<GradeDto>();
        }

        return View(new CreateStudentWithParentDto
        {
            EnrolmentDate = DateOnly.FromDateTime(DateTime.Today)
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> EnrolWizard(CreateStudentWithParentDto dto)
    {
        if (!ModelState.IsValid)
        {
            try { var grades = await _api.GetAsync<List<GradeDto>>("api/academic/grades"); ViewBag.Grades = grades ?? []; }
            catch { ViewBag.Grades = new List<GradeDto>(); }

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
            ModelState.AddModelError("", "API Error: " + ex.Message);

            try { var grades = await _api.GetAsync<List<GradeDto>>("api/academic/grades"); ViewBag.Grades = grades ?? []; }
            catch { ViewBag.Grades = new List<GradeDto>(); }

            return View("CreateStudent", dto);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Staff()
    {
        try
        {
            var staffList = await _api.GetAsync<List<StaffDto>>("api/people/staff");
            return View(staffList ?? []);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Could not load staff list");
            TempData["Error"] = "Could not load staff list.";
            return View(new List<StaffDto>());
        }
    }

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

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> AllocateTeacher(int staffId, int subjectId, int gradeId, bool isHod, string groupName)
    {
        try
        {
            var payload = new
            {
                staffID = staffId,
                subjectID = subjectId,
                gradeID = gradeId,
                isHOD = isHod,
                groupName = groupName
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

    [HttpGet]
    public async Task<IActionResult> AssignSubjects(int studentId)
    {
        try
        {
            var student = await _api.GetAsync<StudentDto>($"api/people/students/{studentId}");
            var allSubjects = await _api.GetAsync<List<SubjectDto>>("api/academic/subjects");
            var enrolledSubjects = await _api.GetAsync<List<StudentSubjectDto>>($"api/academic/student/{studentId}/subjects");

            var enrolledIds = enrolledSubjects?.Select(s => s.SubjectID).ToHashSet() ?? new HashSet<int>();
            var groups = enrolledSubjects?.ToDictionary(s => s.SubjectID, s => s.GroupName) ?? new Dictionary<int, string>();

            ViewBag.Student = student;
            ViewBag.AllSubjects = allSubjects ?? new List<SubjectDto>();
            ViewBag.EnrolledIds = enrolledIds;
            ViewBag.Groups = groups;

            return View();
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Could not load AssignSubjects for student {Id}", studentId);
            TempData["Error"] = "Could not load student details.";
            return RedirectToAction("Students", "People");
        }
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> AssignSubjects(int studentId, List<int> subjectIds, Dictionary<int, string> groupNames)
    {
        try
        {
            var payload = new StudentSubjectSelectionDto
            {
                StudentID = studentId,
                SubjectIDs = subjectIds ?? new List<int>(),
                GroupNames = groupNames ?? new Dictionary<int, string>()
            };

            await _api.PostAsync<StudentSubjectSelectionDto, object>("api/admin/allocations/subjects", payload);
            TempData["Success"] = "Subjects and groups assigned successfully.";
            return RedirectToAction("Students", "People");
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Could not assign subjects for student {Id}", studentId);
            TempData["Error"] = "Could not save subjects. Please try again.";
            return RedirectToAction(nameof(AssignSubjects), new { studentId });
        }
    }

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
        }
    }
}