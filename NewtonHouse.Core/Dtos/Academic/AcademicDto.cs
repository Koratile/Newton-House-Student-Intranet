#nullable disable
using NewtonHouse.Core.Data;
using NewtonHouse.Core.Models;
using System.ComponentModel.DataAnnotations;

namespace NewtonHouse.Core.Dtos.Academic;
//=========GRADE=========//
public class GradeDto
{
    public int GradeID { get; set; }
    public string GradeLevel { get; set; }
    public string ClassSymbol { get; set; }
    public int? ClassTeacherStaffID { get; set; }
    public string ClassTeacherName { get; set; }
    public int StudentCount { get; set; }
}
public class AttendanceRecordDto
{
    public int AttendanceID { get; set; }
    public int StudentID { get; set; }
    public string StudentName { get; set; }
    public DateOnly AttendanceDate { get; set; }
    public byte StatusID { get; set; }
    public string StatusCode { get; set; }
    public string StatusName { get; set; }
    public string Remarks { get; set; }
    public int? RecordedByStaffID { get; set; }
    public string RecordedByStaffName { get; set; }
}
//===============CREATE ATTENDANCE================//
public class CreateAttendanceDto
{
    public int StudentID { get; set; }
    public DateOnly AttendanceDate { get; set; }
    public byte StatusID { get; set; }
    public string Remarks { get; set; }
    public int? RecordedByStaffID { get; set; }
}
//===============UPDATE ATTENDANCE================//
public class UpdateAttendanceDto
{
    public int AttendanceID { get; set; }
    public byte StatusID { get; set; }
    public string Remarks { get; set; }
}
//===============CREATE GRADE================//
public class CreateGradeDto
{
    [Required, StringLength(20)]
    public string GradeLevel { get; set; }

    [Required, StringLength(20)]
    public string ClassSymbol { get; set; }

    public int? ClassTeacherStaffID { get; set; }
}
//===============UPDATE GRADE================//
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
//===============SUBJECT================//
public class SubjectDto
{
    public int SubjectID { get; set; }
    public string Description { get; set; }
    public string SubjectType { get; set; }
}
//===============CREATE SUBJECT================//
public class CreateSubjectDto
{
    [Required, StringLength(500)]
    public string Description { get; set; }

    [Required, StringLength(30)]
    public string SubjectType { get; set; }   // 'Core','Elective','Optional','NSC'
}
//===============UPDATE SUBJECT================//
public class UpdateSubjectDto
{
    [Required]
    public int SubjectID { get; set; }

    [Required, StringLength(500)]
    public string Description { get; set; }

    [Required, StringLength(30)]
    public string SubjectType { get; set; }
}
//===============STUDENT <-> SUBJECT================//
public class StudentSubjectDto
{
    public int StudentID { get; set; }
    public int SubjectID { get; set; }
    public string SubjectDescription { get; set; }
    public string SubjectType { get; set; }
    public DateTime EnrolledOn { get; set; }
}
//===============ENROLL SUBJECTS================//
public class EnrollSubjectsRequest
{
    [Required]
    public int StudentID { get; set; }

    [Required, MinLength(1)]
    public List<int> SubjectIDs { get; set; } = [];
}
//===============ASSESSMENT TYPE================//
public class AssessmentTypeDto
{
    public byte AssessmentTypeID { get; set; }
    public string Code { get; set; }
    public string DisplayName { get; set; }
    public short SortOrder { get; set; }
}
//===========ASSESSMENT STATUS===========//
public class AssessmentStatusDto
{
    public byte AssessmentStatusID { get; set; }
    public string Code { get; set; }
    public string DisplayName { get; set; }
    public short SortOrder { get; set; }
}
//==========ASSESSMENT===========//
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
    public DateOnly? AssessmentDate { get; set; }
    public DateTime? DueDate { get; set; }
    public decimal TotalMarks { get; set; }
    public int GradeID { get; set; }
    public string GradeName { get; set; }
    public int SubjectID { get; set; }
    public string SubjectName { get; set; }
    public int? CreatedByStaffID { get; set; }
    public string CreatedByName { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<AssessmentResultDto> Results { get; set; } = [];
}
public class AssessmentItemDto
{
    public int AssessmentID { get; set; }
    public string AssessmentName { get; set; }
    public string Subject { get; set; }
    public string Type { get; set; }
    public decimal TotalMarks { get; set; }
    public DateTime DueDate { get; set; }
    public bool IsCompleted { get; set; }
}
public class CreateAssessmentDto
{
    [Required, StringLength(100)]
    public string AssessmentName { get; set; }
    [Required]
    public byte AssessmentTypeID { get; set; }
    public byte AssessmentStatusID { get; set; } = 1;   // Draft
    [Required]
    public DateTime AssessmentDate { get; set; }
    public DateTime? DueDate { get; set; }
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
    public DateOnly AssessmentDate { get; set; }
    public DateOnly? DueDate { get; set; }
    [Range(0, 1000)]
    public decimal TotalMarks { get; set; }
    [Required]
    public int GradeID { get; set; }
    [Required]
    public int SubjectID { get; set; }
}
// =============ASSESSMENT RESULT=============//
public class AssessmentResultDto
{
    public int ResultID { get; set; }
    public int AssessmentID { get; set; }
    public int StudentID { get; set; }
    public string StudentName { get; set; }
    public decimal? Mark { get; set; }
    public decimal TotalMarks { get; set; }
    public DateTime RecordedAt { get; set; }
}
//==========CREATE ASSESSMENT RESULT===========//

public class CreateAssessmentResultDto
{
    [Required] public int AssessmentID { get; set; }
    [Required]public int StudentID { get; set; }
    [Range(0, 1000)]public decimal? Mark { get; set; }
}
//==========TIMETABLE===========//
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
public class MarkEntryItemDto
{
    public int StudentID { get; set; }
    public decimal? Mark { get; set; }
}
public class MarkEntryRequestDto
{
    public List<MarkEntryItemDto> Marks { get; set; } = new();
}
public class HomeworkDto
{
    public int HomeworkID { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public DateOnly DueDate { get; set; }
    public int GradeID { get; set; }
    public string GradeName { get; set; }
    public int SubjectID { get; set; }
    public string SubjectName { get; set; }
    public int AssignedByStaffID { get; set; }
    public string AssignedByStaffName { get; set; }
    public DateTime CreatedAt { get; set; }
}
public class CreateHomeworkDto
{
    public string Title { get; set; }
    public string Description { get; set; }
    public DateOnly DueDate { get; set; }
    public int GradeID { get; set; }
    public int SubjectID { get; set; }
    public int AssignedByStaffID { get; set; }
}

public class UpdateHomeworkDto
{
    public int HomeworkID { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public DateOnly DueDate { get; set; }
    public int GradeID { get; set; }
    public int SubjectID { get; set; }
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
public class MarkRecordDto
{
    public int ResultID { get; set; }
    public string Subject { get; set; }
    public string AssessmentName { get; set; }
    public string AssessmentType { get; set; }
    public decimal MarkObtained { get; set; }
    public decimal TotalMarks { get; set; }
    public DateTime DateRecorded { get; set; }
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
    public LearningSupportUpdateDto LatestSupportUpdate { get; set; }    // ← was string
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
    public DateTime? PublishedAt { get; set; }
    public DateTime CreatedAt { get; set; }         
}

public class TeacherCommentSummaryDto
{
    public int CommentID { get; set; }
    public string CommentText { get; set; }
    public DateOnly CommentDate { get; set; }
    public string StaffName { get; set; }
}
