#nullable disable
using NewtonHouse.Core.Data;
using System.ComponentModel.DataAnnotations;

namespace NewtonHouse.ViewModels;

public class AcademicOverviewViewModel
{
    public double OverallAverage { get; set; }
    public int SubjectCount { get; set; }
    public int UpcomingAssessmentCount { get; set; }
    public ReportCardSummary LatestReportCard { get; set; }
    public List<AcademicTrendPoint> Trend { get; set; } = new();
    public List<AssessmentItem> UpcomingAssessments { get; set; } = new();
    public TeacherCommentItem LatestComment { get; set; }
    public LearningSupportUpdate LatestSupportUpdate { get; set; }
}

public class AcademicStudentHeader
{
    public string StudentName { get; set; } = string.Empty;
    public string Grade { get; set; } = string.Empty;
    public string ClassTeacher { get; set; } = string.Empty;
    public double OverallAverage { get; set; }
}

public class AcademicTrendPoint
{
    public string Term { get; set; } = string.Empty;
    public double OverallAverage { get; set; }
}

public class SubjectTrend
{
    public string Subject { get; set; } = string.Empty;
    public double Term1 { get; set; }
    public double Term2 { get; set; }
    public double Term3 { get; set; }
    public double Change => Math.Round(Term3 - Term1, 1);
}

public class SubjectSummary
{
    public string SubjectName { get; set; } = string.Empty;
    public string TeacherName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public double CurrentMark { get; set; }
}

public class MarkRecord
{
    public string Subject { get; set; } = string.Empty;
    public string AssessmentName { get; set; } = string.Empty;
    public string AssessmentType { get; set; } = string.Empty;
    public double MarkObtained { get; set; }
    public double TotalMarks { get; set; }

    // Not in the new schema; retained as 0 for compatibility with the view.
    public double Weighting { get; set; }

    public DateTime DateRecorded { get; set; }            // datetime2 NOT NULL
    public double Percentage => TotalMarks > 0 ? Math.Round(MarkObtained / TotalMarks * 100, 1) : 0;
}

public class TeacherSummary
{
    public string FullName { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string Office { get; set; } = string.Empty;
    public string ConsultationTimes { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
}

public class AssessmentItem
{
    public string AssessmentName { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public decimal TotalMarks { get; set; }               // was int — matches AssessmentItemDto.TotalMarks
    public double Weighting { get; set; }
    public DateOnly? DueDate { get; set; }                // was DateTime — DB is date NULL
    public bool IsCompleted { get; set; }
}

public class TeacherCommentItem
{
    public string TeacherName { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public DateOnly DatePosted { get; set; }              // was DateTime — DB is date NOT NULL
    public string Comment { get; set; } = string.Empty;
}

public class ReportCardSummary
{
    public int ReportCardID { get; set; }
    public int StudentID { get; set; }

    // was int, DB returns "Term 1" etc. as string
    public string Term { get; set; } = string.Empty;

    public int Year { get; set; }
    public string Grade { get; set; } = string.Empty;
    public double AverageMark { get; set; }
    public string ClassTeacher { get; set; } = string.Empty;
    public DateTime DateIssued { get; set; }              // datetime2 NULL

    // "Draft", "PendingReview", "Approved", "Published", "Archived", "Withdrawn"
    public string Status { get; set; } = string.Empty;
}

public class LearningSupportUpdate
{
    public int UpdateID { get; set; }
    public int StudentID { get; set; }

    [Display(Name = "Title")]
    public string Title { get; set; }

    [Display(Name = "Category")]
    public byte Category { get; set; }

    [Display(Name = "Update")]
    public string Update { get; set; }

    [Display(Name = "Next Steps")]
    public string NextSteps { get; set; }

    [Display(Name = "Support Staff")]
    public string SupportStaff { get; set; }

    [Display(Name = "Date Posted")]
    public DateTime DatePosted { get; set; }              // datetime2 NOT NULL
}