#nullable disable
using NewtonHouse.Core.Data;
using NewtonHouse.Core.Models;
using System.ComponentModel.DataAnnotations;

namespace NewtonHouse.Core.Dtos.Academic;
public class ClassDto
{
    public int ClassID { get; set; }
    public int GradeID { get; set; }
    public string GradeLevel { get; set; }
    public string ClassSymbol { get; set; }
    public int? ClassTeacherStaffID { get; set; }
    public string ClassTeacherName { get; set; }
    public int StudentCount { get; set; }
}

public class CreateClassDto
{
    public int GradeID { get; set; }
    public string ClassSymbol { get; set; }
    public int? ClassTeacherStaffID { get; set; }
}
public class GradeDto
{
    public int GradeID { get; set; }
    public string GradeLevel { get; set; }
    public int StudentCount { get; set; }
    public List<ClassDto> Classes { get; set; } = [];
}
public class UpdateClassDto
{
    public string ClassSymbol { get; set; }
    public int? ClassTeacherStaffID { get; set; }
}

public class CreateGradeDto
{
    [Required, StringLength(20)]
    public string GradeLevel { get; set; }

    [Required, StringLength(20)]
    public string ClassSymbol { get; set; }

    public int? ClassTeacherStaffID { get; set; }
}

public class UpdateGradeDto
{
    [Required]
    public int GradeID { get; set; }

    [Required, StringLength(20)]
    public string GradeLevel { get; set; }

    [Required, StringLength(20)]
    public string ClassSymbol { get; set; }

    public int? ClassTeacherStaffID { get; set; }
}

// =========== SECTION 2 — SUBJECT ===================
public class SubjectDto
{
    public int SubjectID { get; set; }
    public string Description { get; set; }
    public string SubjectType { get; set; }
}

public class CreateSubjectDto
{
    [Required, StringLength(500)]
    public string Description { get; set; }

    [Required, StringLength(30)]
    public string SubjectType { get; set; }   // 'Core','Elective','Optional','NSC'
}

public class UpdateSubjectDto
{
    [Required]
    public int SubjectID { get; set; }

    [Required, StringLength(500)]
    public string Description { get; set; }

    [Required, StringLength(30)]
    public string SubjectType { get; set; }
}

public class StudentSubjectDto
{
    public int StudentID { get; set; }
    public int SubjectID { get; set; }
    public string SubjectDescription { get; set; }
    public string SubjectType { get; set; }
    public DateTime EnrolledOn { get; set; }              // datetime2 NOT NULL
    public string GroupName { get; set; }

}

public class EnrollSubjectsRequest
{
    [Required]
    public int StudentID { get; set; }

    [Required, MinLength(1)]
    public List<int> SubjectIDs { get; set; } = [];
}

// =========== SECTION 3 — ATTENDANCE ===================
public class AttendanceRecordDto
{
    public int AttendanceID { get; set; }
    public int StudentID { get; set; }
    public string StudentName { get; set; }
    public DateOnly AttendanceDate { get; set; }          // date NOT NULL
    public byte StatusID { get; set; }
    public string StatusCode { get; set; }
    public string StatusName { get; set; }
    public string Remarks { get; set; }
    public int? RecordedByStaffID { get; set; }
    public string RecordedByStaffName { get; set; }
}

public class CreateAttendanceDto
{
    public int StudentID { get; set; }
    public DateOnly AttendanceDate { get; set; }          // date NOT NULL
    public byte StatusID { get; set; }
    public string Remarks { get; set; }
    public int? RecordedByStaffID { get; set; }
}

public class UpdateAttendanceDto
{
    public int AttendanceID { get; set; }
    public byte StatusID { get; set; }
    public string Remarks { get; set; }
}

// =========== SECTION 4 — ASSESSMENT TYPE / STATUS (LOOKUPS) ===================
public class AssessmentTypeDto
{
    public byte AssessmentTypeID { get; set; }
    public string Code { get; set; }
    public string DisplayName { get; set; }
    public short SortOrder { get; set; }
}

public class AssessmentStatusDto
{
    public byte AssessmentStatusID { get; set; }
    public string Code { get; set; }
    public string DisplayName { get; set; }
    public short SortOrder { get; set; }
}

// =========== SECTION 5 — ASSESSMENT (READ) ===================
public class AssessmentDto
{
    public int AssessmentID { get; set; }
    public string AssessmentName { get; set; }
    public byte AssessmentTypeID { get; set; }
    public string AssessmentTypeCode { get; set; }
    public string AssessmentTypeName { get; set; }
    public byte AssessmentStatusID { get; set; }
    public string AssessmentStatusCode { get; set; }
    public string AssessmentStatusName { get; set; }
    public DateOnly AssessmentDate { get; set; }          // date NOT NULL
    public DateOnly? DueDate { get; set; }                // date NULL
    public decimal TotalMarks { get; set; }
    public int GradeID { get; set; }
    public string GradeName { get; set; }
    public int SubjectID { get; set; }
    public string SubjectName { get; set; }
    public int? CreatedByStaffID { get; set; }
    public string CreatedByName { get; set; }
    public DateTime CreatedAt { get; set; }               // datetime2 NOT NULL
    public List<AssessmentResultDto> Results { get; set; } = [];
}

// Compact item used by dashboards / calendar / student upcoming list
public class AssessmentItemDto
{
    public int AssessmentID { get; set; }
    public string AssessmentName { get; set; }
    public string Subject { get; set; }
    public string Type { get; set; }
    public decimal TotalMarks { get; set; }
    public DateOnly? DueDate { get; set; }                // date NULL
    public bool IsCompleted { get; set; }
}

// =========== SECTION 6 — ASSESSMENT (CREATE / UPDATE) ===================
public class CreateAssessmentDto
{
    [Required, StringLength(100)]
    public string AssessmentName { get; set; }

    [Required]
    public byte AssessmentTypeID { get; set; }

    public byte AssessmentStatusID { get; set; } = AssessmentStatusCodes.Draft;

    [Required]
    public DateOnly AssessmentDate { get; set; }          // date NOT NULL

    public DateOnly? DueDate { get; set; }                // date NULL

    [Range(0, 1000)]
    public decimal TotalMarks { get; set; } = 100;

    [Required]
    public int GradeID { get; set; }

    [Required]
    public int SubjectID { get; set; }
    public int? CreatedByStaffID { get; set; }
}

public class UpdateAssessmentDto
{
    [Required]
    public int AssessmentID { get; set; }

    [Required, StringLength(100)]
    public string AssessmentName { get; set; }

    [Required]
    public byte AssessmentTypeID { get; set; }

    [Required]
    public byte AssessmentStatusID { get; set; }

    [Required]
    public DateOnly AssessmentDate { get; set; }          // date NOT NULL

    public DateOnly? DueDate { get; set; }                // date NULL

    [Range(0, 1000)]
    public decimal TotalMarks { get; set; }

    [Required]
    public int GradeID { get; set; }

    [Required]
    public int SubjectID { get; set; }
}

// =========== SECTION 7 — ASSESSMENT RESULT / MARK ENTRY ===================
public class AssessmentResultDto
{
    public int ResultID { get; set; }
    public int AssessmentID { get; set; }
    public int StudentID { get; set; }
    public string StudentName { get; set; }
    public decimal? Mark { get; set; }
    public decimal TotalMarks { get; set; }
    public DateTime RecordedAt { get; set; }              // datetime2 NOT NULL
}

public class CreateAssessmentResultDto
{
    [Range(1, int.MaxValue)] public int AssessmentID { get; set; }
    [Range(1, int.MaxValue)] public int StudentID { get; set; }
    [Range(0, 1000)] public decimal? Mark { get; set; }
}

public class MarkEntryItemDto
{
    public int StudentID { get; set; }
    public decimal? Mark { get; set; }
}

public class MarkEntryRequestDto
{
    public List<MarkEntryItemDto> Marks { get; set; } = [];
}

// =========== SECTION 8 — TIMETABLE ===================
public class TimetableDto
{
    public int TimetableID { get; set; }
    public int GradeID { get; set; }
    public string GradeName { get; set; }
    public int SubjectID { get; set; }
    public string SubjectName { get; set; }
    public int StaffID { get; set; }
    public string StaffName { get; set; }
    public int? LocationID { get; set; }
    public string LocationName { get; set; }
    public Data.DayOfWeek DayOfWeek { get; set; }
    public Period Period { get; set; }
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
}

public class CreateTimetableDto
{
    [Required]
    public int GradeID { get; set; }

    [Required]
    public int SubjectID { get; set; }

    [Required]
    public int StaffID { get; set; }

    public int? LocationID { get; set; }

    [Required]
    public Data.DayOfWeek DayOfWeek { get; set; }

    [Required]
    public Period Period { get; set; }

    [Required]
    public TimeOnly StartTime { get; set; }

    [Required]
    public TimeOnly EndTime { get; set; }
}

// =========== SECTION 9 — HOMEWORK ===================
public class HomeworkDto
{
    public int HomeworkID { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public DateOnly DueDate { get; set; }                 // date NOT NULL
    public int GradeID { get; set; }
    public string GradeName { get; set; }
    public int SubjectID { get; set; }
    public string SubjectName { get; set; }
    public int AssignedByStaffID { get; set; }
    public string AssignedByStaffName { get; set; }
    public DateTime CreatedAt { get; set; }               // datetime2 NOT NULL
}

public class CreateHomeworkDto
{
    public string Title { get; set; }
    public string Description { get; set; }
    public DateOnly DueDate { get; set; }                 // date NOT NULL
    public int GradeID { get; set; }
    public int SubjectID { get; set; }
    public int AssignedByStaffID { get; set; }
}

public class UpdateHomeworkDto
{
    public int HomeworkID { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public DateOnly DueDate { get; set; }                 // date NOT NULL
    public int GradeID { get; set; }
    public int SubjectID { get; set; }
}

// =========== SECTION 10 — STUDENT ACADEMIC TABS ===================
// (marks, subjects, teachers, trends, overview)
public class MarkRecordDto
{
    public int ResultID { get; set; }
    public string Subject { get; set; }
    public string AssessmentName { get; set; }
    public string AssessmentType { get; set; }
    public decimal MarkObtained { get; set; }
    public decimal TotalMarks { get; set; }
    public DateTime DateRecorded { get; set; }

    public double Percentage => TotalMarks > 0
        ? Math.Round((double)(MarkObtained / TotalMarks * 100), 1)
        : 0;
}
public class TeacherSummaryDto
{
    public int StaffID { get; set; }
    public string FullName { get; set; }
    public string Subject { get; set; }
    public string Email { get; set; }
    public string Phone { get; set; }
    public string Office { get; set; }
    public string ConsultationHours { get; set; }
}

public class SubjectSummaryDto
{
    public int SubjectID { get; set; }
    public string SubjectName { get; set; }
    public string Description { get; set; }
    public string TeacherName { get; set; }
    public double CurrentMark { get; set; }
}

public class AcademicOverviewDto
{
    public decimal? OverallAverage { get; set; }
    public int SubjectCount { get; set; }
    public int UpcomingAssessmentCount { get; set; }
    public List<AcademicTrendPointDto> Trend { get; set; } = [];
    public List<AssessmentItemDto> UpcomingAssessments { get; set; } = [];
    public ReportCardSummaryDto LatestReportCard { get; set; }
    public TeacherCommentSummaryDto LatestComment { get; set; }
    public LearningSupportUpdateDto LatestSupportUpdate { get; set; }
}

public class AcademicTrendPointDto
{
    public string Term { get; set; }
    public decimal OverallAverage { get; set; }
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
public class TeacherStudentDto
{
    public int StaffID { get; set; }
    public int SubjectID { get; set; }
    public string SubjectName { get; set; }
    public int StudentID { get; set; }
    public string StudentName { get; set; }
    public string GradeName { get; set; }
    public double CurrentMark { get; set; }
}

// =========== SECTION 11 — REPORT CARDS ===================
public class ReportCardSummaryDto
{
    public int ReportCardID { get; set; }
    public int StudentID { get; set; }
    public string StudentName { get; set; }
    public short AcademicYear { get; set; }
    public string Term { get; set; }
    public string GradeName { get; set; }
    public string ClassTeacherName { get; set; }
    public decimal? OverallAverage { get; set; }
    public string StatusCode { get; set; }
    public DateTime? PublishedAt { get; set; }            // datetime2 NULL
    public DateTime CreatedAt { get; set; }               // datetime2 NOT NULL
}

public class TeacherCommentSummaryDto
{
    public int CommentID { get; set; }
    public string CommentText { get; set; }
    public DateTime CommentDate { get; set; }             // date NOT NULL
    public string StaffName { get; set; }
}
// =========== SECTION 12 — SUBJECT TRENDS (PER TERM) ===================
public class SubjectTrendDto
{
    public string Subject { get; set; }
    public decimal Term1 { get; set; }
    public decimal Term2 { get; set; }
    public decimal Term3 { get; set; }
    public decimal Change => Math.Round(Term3 - Term1, 1);
}