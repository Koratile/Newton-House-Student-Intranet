using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NewtonHouse.ViewModels;

namespace NewtonHouse.Controllers;

[Authorize]
public class AcademicController : Controller
{
    public IActionResult Index() => View(EmptyOverview());

    public IActionResult Subjects() => View(new List<SubjectSummary>());

    public IActionResult Marks() => View(new List<MarkRecord>());

    public IActionResult Teachers() => View(new List<TeacherSummary>());

    public IActionResult Assessments() => View(new List<AssessmentItem>());

    public IActionResult Trends()
    {
        ViewBag.SubjectTrends = new List<SubjectTrend>();
        return View(new List<AcademicTrendPoint>());
    }

    public IActionResult ReportCards() => View(new List<ReportCardSummary>());

    public IActionResult Comments() => View(new List<TeacherCommentItem>());

    public IActionResult LearningSupport() => View(new List<LearningSupportUpdate>());

    private static AcademicOverviewViewModel EmptyOverview() => new()
    {
        OverallAverage = 0,
        SubjectCount = 0,
        UpcomingAssessmentCount = 0,
        Trend = new List<AcademicTrendPoint>(),
        UpcomingAssessments = new List<AssessmentItem>(),
        LatestReportCard = null,
        LatestComment = null,
        LatestSupportUpdate = null
    };
}