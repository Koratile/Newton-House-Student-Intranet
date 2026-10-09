namespace NewtonHouse.Core.Dtos.Academic;

public class AcademicOverviewDto
{
    public double OverallAverage { get; set; }
    public int SubjectCount { get; set; }
    public int UpcomingAssessmentCount { get; set; }
    public ReportCardSummaryDto? LatestReportCard { get; set; }
    public List<AcademicTrendPointDto> Trend { get; set; } = new();
    public List<AssessmentItemDto> UpcomingAssessments { get; set; } = new();
    public TeacherCommentItemDto? LatestComment { get; set; }
    public LearningSupportUpdateDto? LatestSupportUpdate { get; set; }
}