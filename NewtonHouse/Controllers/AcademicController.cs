#nullable disable
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NewtonHouse.Core.Clients;
using NewtonHouse.Core.Dtos.Academic;
using NewtonHouse.Core.Dtos.Staff;
using NewtonHouse.Core.Dtos.Student;
using NewtonHouse.ViewModels;

namespace NewtonHouse.Controllers;

[Authorize]
public class AcademicController(ApiClient _api) : Controller
{
    // ------------------------------------------------------------
    // GET /Academic  (index / overview)
    // ------------------------------------------------------------
    public async Task<IActionResult> Index(int? studentId = null)
    {
        var id = await ResolveStudentIdAsync(studentId);
        if (id is null) return Forbid();

        await LoadHeaderAsync(id.Value);

        var dto = await _api.GetAsync<AcademicOverviewDto>($"api/academic/overview?studentId={id.Value}");

        if (dto is null)
        {
            ViewData["Title"] = "Academic Centre";
            return View(new AcademicOverviewViewModel());
        }

        var vm = new AcademicOverviewViewModel
        {
            OverallAverage = (double)(dto.OverallAverage ?? 0),
            SubjectCount = dto.SubjectCount,
            UpcomingAssessmentCount = dto.UpcomingAssessmentCount,
            Trend = [.. dto.Trend.Select(t => new AcademicTrendPoint
            {
                Term = t.Term,
                OverallAverage = (double)t.OverallAverage
            })],
            UpcomingAssessments = [.. dto.UpcomingAssessments.Select(a => new AssessmentItem
            {
                AssessmentName = a.AssessmentName,
                Subject = a.SubjectName,
                Type = a.TypeCode,
                TotalMarks = (int)a.TotalMarks,
                Weighting = 0,
                DueDate = a.DueDate?.ToDateTime(TimeOnly.MinValue) ?? DateTime.Today,
                IsCompleted = false
            })],
            LatestReportCard = dto.LatestReportCard != null
                ? new ReportCardSummary
                {
                    ReportCardID = dto.LatestReportCard.ReportCardID,
                    Term = dto.LatestReportCard.Term,
                    Year = dto.LatestReportCard.AcademicYear,
                    Grade = dto.LatestReportCard.GradeName,
                    AverageMark = (double)(dto.LatestReportCard.OverallAverage ?? 0),
                    Status = dto.LatestReportCard.StatusCode,
                    DateIssued = dto.LatestReportCard.PublishedAt ?? DateTime.UtcNow
                }
                : null,
            LatestComment = dto.LatestComment != null
                ? new TeacherCommentItem
                {
                    TeacherName = dto.LatestComment.StaffName,
                    DatePosted = dto.LatestComment.CommentDate.ToDateTime(TimeOnly.MinValue),
                    Comment = dto.LatestComment.CommentText
                }
                : null,
            LatestSupportUpdate = dto.LatestSupportUpdate != null
                ? new LearningSupportUpdate
                {
                    UpdateID = dto.LatestSupportUpdate.UpdateID,
                    StudentID = dto.LatestSupportUpdate.StudentID,
                    Title = dto.LatestSupportUpdate.Title,
                    Category = dto.LatestSupportUpdate.CategoryID,
                    Update = dto.LatestSupportUpdate.Update,
                    NextSteps = dto.LatestSupportUpdate.NextSteps,
                    SupportStaff = dto.LatestSupportUpdate.SupportStaff,
                    DatePosted = dto.LatestSupportUpdate.DatePosted
                }
                : null
        };

        ViewData["Title"] = "Academic Centre";
        return View(vm);
    }

    // ------------------------------------------------------------
    // GET /Academic/Subjects
    // ------------------------------------------------------------
    public async Task<IActionResult> Subjects(int? studentId = null)
    {
        var id = await ResolveStudentIdAsync(studentId);
        if (id is null) return Forbid();

        await LoadHeaderAsync(id.Value);

        var data = await _api.GetAsync<List<SubjectSummaryDto>>($"api/academic/student/{id.Value}/subjects");

        var vms = (data ?? [])
            .Select(d => new SubjectSummary
            {
                SubjectName = d.SubjectName,
                TeacherName = d.TeacherName ?? "—",
                Description = d.Description,
                CurrentMark = d.CurrentMark
            })
            .ToList();

        ViewData["Title"] = "Subjects";
        return View(vms);
    }

    // ------------------------------------------------------------
    // GET /Academic/Marks
    // ------------------------------------------------------------
    public async Task<IActionResult> Marks(int? studentId = null)
    {
        var id = await ResolveStudentIdAsync(studentId);
        if (id is null) return Forbid();

        await LoadHeaderAsync(id.Value);

        var data = await _api.GetAsync<List<MarkRecordDto>>($"api/academic/student/{id.Value}/marks");

        var vms = (data ?? [])
            .Select(d => new MarkRecord
            {
                Subject = d.Subject,
                AssessmentName = d.AssessmentName,
                AssessmentType = d.AssessmentType,
                MarkObtained = (double)d.MarkObtained,
                TotalMarks = (double)d.TotalMarks,
                Weighting = 0,
                DateRecorded = d.DateRecorded
            })
            .ToList();

        ViewData["Title"] = "Marks";
        return View(vms);
    }

    // ------------------------------------------------------------
    // GET /Academic/Teachers
    // ------------------------------------------------------------
    public async Task<IActionResult> Teachers(int? studentId = null)
    {
        var id = await ResolveStudentIdAsync(studentId);
        if (id is null) return Forbid();

        await LoadHeaderAsync(id.Value);

        var contacts = await _api.GetAsync<List<TeacherContactDto>>("api/contacts");
        var subjects = await _api.GetAsync<List<SubjectSummaryDto>>($"api/academic/student/{id.Value}/subjects");

        var subjectTeacherMap = (subjects ?? [])
            .Where(s => !string.IsNullOrEmpty(s.TeacherName))
            .ToDictionary(s => s.TeacherName, s => s.SubjectName);

        var vms = (contacts ?? [])
            .Where(t => subjectTeacherMap.ContainsKey(t.Fullname))
            .Select(t => new TeacherSummary
            {
                FullName = t.Fullname,
                Subject = subjectTeacherMap[t.Fullname],
                Office = "—",
                ConsultationTimes = "By appointment",
                Email = t.Email ?? "—",
                Phone = t.ContactNumber ?? "—"
            })
            .ToList();

        ViewData["Title"] = "Teachers";
        return View(vms);
    }

    // ------------------------------------------------------------
    // GET /Academic/Assessments
    // ------------------------------------------------------------
    public async Task<IActionResult> Assessments(int? studentId = null)
    {
        var id = await ResolveStudentIdAsync(studentId);
        if (id is null) return Forbid();

        await LoadHeaderAsync(id.Value);

        var data = await _api.GetAsync<List<AssessmentItemDto>>($"api/academic/student/{id.Value}/assessments");

        var vms = (data ?? [])
            .Select(d => new AssessmentItem
            {
                AssessmentName = d.AssessmentName,
                Subject = d.SubjectName,
                Type = d.TypeCode,
                TotalMarks = (int)d.TotalMarks,
                Weighting = 0,
                DueDate = d.DueDate?.ToDateTime(TimeOnly.MinValue) ?? DateTime.Today,
                IsCompleted = d.DueDate.HasValue && d.DueDate.Value < DateOnly.FromDateTime(DateTime.Today)
            })
            .ToList();

        ViewData["Title"] = "Assessments";
        return View(vms);
    }

    // ------------------------------------------------------------
    // GET /Academic/Trends
    // ------------------------------------------------------------
    public async Task<IActionResult> Trends(int? studentId = null)
    {
        var id = await ResolveStudentIdAsync(studentId);
        if (id is null) return Forbid();

        await LoadHeaderAsync(id.Value);

        var trendData = await _api.GetAsync<List<AcademicTrendPointDto>>($"api/academic/student/{id.Value}/trends");
        var perfData = await _api.GetAsync<StudentPerformanceDto>($"api/academic/student/{id.Value}/performance");

        var vms = (trendData ?? [])
            .Select(t => new AcademicTrendPoint
            {
                Term = t.Term,
                OverallAverage = (double)t.OverallAverage
            })
            .ToList();

        var subjectTrends = (perfData?.Subjects ?? [])
            .Select(s => new SubjectTrend
            {
                Subject = s.SubjectName,
                Term1 = (double)s.AveragePercentage,
                Term2 = (double)s.AveragePercentage,
                Term3 = (double)s.AveragePercentage
            })
            .ToList();

        ViewBag.SubjectTrends = subjectTrends;
        ViewData["Title"] = "Academic Trends";
        return View(vms);
    }

    // ------------------------------------------------------------
    // GET /Academic/ReportCards
    // ------------------------------------------------------------
    public async Task<IActionResult> ReportCards(int? studentId = null)
    {
        var id = await ResolveStudentIdAsync(studentId);
        if (id is null) return Forbid();

        await LoadHeaderAsync(id.Value);

        var data = await _api.GetAsync<List<ReportCardSummaryDto>>($"api/academic/student/{id.Value}/report-cards");

        var vms = (data ?? [])
            .Select(d => new ReportCardSummary
            {
                ReportCardID = d.ReportCardID,
                StudentID = d.StudentID,
                Term = d.Term,
                Year = d.AcademicYear,
                Grade = d.GradeName,
                AverageMark = (double)(d.OverallAverage ?? 0),
                ClassTeacher = "—",
                Status = d.StatusCode,
                DateIssued = d.PublishedAt ?? DateTime.UtcNow
            })
            .ToList();

        ViewData["Title"] = "Report Cards";
        return View(vms);
    }

    // ------------------------------------------------------------
    // GET /Academic/Comments
    // ------------------------------------------------------------
    public async Task<IActionResult> Comments(int? studentId = null)
    {
        var id = await ResolveStudentIdAsync(studentId);
        if (id is null) return Forbid();

        await LoadHeaderAsync(id.Value);

        var data = await _api.GetAsync<List<TeacherCommentSummaryDto>>($"api/academic/student/{id.Value}/comments");

        var vms = (data ?? [])
            .Select(c => new TeacherCommentItem
            {
                TeacherName = c.StaffName,
                Subject = "",
                DatePosted = c.CommentDate.ToDateTime(TimeOnly.MinValue),
                Comment = c.CommentText
            })
            .ToList();

        ViewData["Title"] = "Teacher Comments";
        return View(vms);
    }

    // ------------------------------------------------------------
    // GET /Academic/LearningSupport
    // ------------------------------------------------------------
    public async Task<IActionResult> LearningSupport(int? studentId = null)
    {
        var id = await ResolveStudentIdAsync(studentId);
        if (id is null) return Forbid();

        await LoadHeaderAsync(id.Value);

        var data = await _api.GetAsync<List<LearningSupportUpdateDto>>($"api/wellness/students/{id.Value}/support-updates");

        var vms = (data ?? [])
            .Select(d => new LearningSupportUpdate
            {
                UpdateID = d.UpdateID,
                StudentID = d.StudentID,
                Title = d.Title,
                Category = d.CategoryID,
                Update = d.Update,
                NextSteps = d.NextSteps,
                SupportStaff = d.SupportStaff,
                DatePosted = d.DatePosted
            })
            .ToList();

        ViewData["Title"] = "Learning Support";
        return View(vms);
    }

    // ------------------------------------------------------------
    // HELPERS
    // ------------------------------------------------------------

    private async Task<int?> ResolveStudentIdAsync(int? requested)
    {
        if (User.IsInRole("Admin") || User.IsInRole("Teacher") || User.IsInRole("HeadOfDepartment"))
            return requested;

        var userIdStr = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (!int.TryParse(userIdStr, out var userId)) return null;

        if (User.IsInRole("Student"))
        {
            return await _api.GetAsync<int?>($"api/students/by-user/{userId}");
        }

        if (User.IsInRole("Parent"))
        {
            if (requested.HasValue)
                return requested;

            return await _api.GetAsync<int?>($"api/students/by-parent-user/{userId}");
        }

        return null;
    }

    private async Task LoadHeaderAsync(int studentId)
    {
        var data = await _api.GetAsync<StudentDto>($"api/students/{studentId}");

        if (data != null)
        {
            ViewBag.StudentName = data.Fullname;
            ViewBag.Grade = $"{data.GradeLevel} {data.ClassSymbol}".Trim();
            ViewBag.ClassTeacher = data.ClassTeacher ?? "—";
            ViewBag.OverallAverage = (double)(data.AttendanceRate ?? 0);
        }
    }
}