#nullable disable
namespace NewtonHouse.Core.Dtos.Academic;

public class AcademicOverviewDto
{
    public decimal? OverallAverage { get; set; }
    public int SubjectCount { get; set; }
    public int UpcomingAssessmentCount { get; set; }
    public List<AcademicTrendPointDto> Trend { get; set; } = [];
    public List<AssessmentItemDto> UpcomingAssessments { get; set; } = [];
    public ReportCardSummaryDto LatestReportCard { get; set; }
    public TeacherCommentSummaryDto LatestComment { get; set; }
    public LearningSupportUpdateDto LatestSupportUpdate { get; set; }    // ← was string
}

public class AcademicTrendPointDto
{
    public string Term { get; set; }
    public decimal OverallAverage { get; set; }
}

public class AssessmentItemDto
{
    public int AssessmentID { get; set; }
    public string AssessmentName { get; set; }
    public string SubjectName { get; set; }
    public DateOnly? DueDate { get; set; }
    public decimal TotalMarks { get; set; }
    public string TypeCode { get; set; }
}

public class StudentPerformanceDto
{
    public int StudentID { get; set; }
    public string StudentName { get; set; }
    public string GradeName { get; set; }
    public decimal? OverallAverage { get; set; }
    public List<SubjectPerformanceDto> Subjects { get; set; } = [];
}

public class SubjectPerformanceDto
{
    public int SubjectID { get; set; }
    public string SubjectName { get; set; }
    public int AssessmentCount { get; set; }
    public decimal AveragePercentage { get; set; }
    public decimal BestPercentage { get; set; }
    public decimal WeakestPercentage { get; set; }
}

public class ReportCardSummaryDto
{
    public int ReportCardID { get; set; }
    public int StudentID { get; set; }              // ← NEW
    public string StudentName { get; set; }         // ← NEW
    public short AcademicYear { get; set; }
    public string Term { get; set; }
    public string GradeName { get; set; }           // ← NEW
    public string ClassTeacherName { get; set; }    // ← NEW
    public decimal? OverallAverage { get; set; }
    public string StatusCode { get; set; }
    public DateTime? PublishedAt { get; set; }
    public DateTime CreatedAt { get; set; }         // ← NEW
}

public class TeacherCommentSummaryDto
{
    public int CommentID { get; set; }
    public string CommentText { get; set; }
    public DateOnly CommentDate { get; set; }
    public string StaffName { get; set; }
}