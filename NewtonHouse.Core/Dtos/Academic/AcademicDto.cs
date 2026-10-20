#nullable disable
using NewtonHouse.Core.Data;
using NewtonHouse.Core.Models;
using System.ComponentModel.DataAnnotations;

namespace NewtonHouse.Core.Dtos.Academic;

// ============================================================
// GRADE
// ============================================================

public class GradeDto
{
    public int GradeID { get; set; }
    public string GradeLevel { get; set; }
    public string ClassSymbol { get; set; }
    public int? ClassTeacherStaffID { get; set; }
    public string ClassTeacherName { get; set; }
    public int StudentCount { get; set; }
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

// ============================================================
// SUBJECT
// ============================================================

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

// ============================================================
// STUDENT ↔ SUBJECT
// ============================================================

public class StudentSubjectDto
{
    public int StudentID { get; set; }
    public int SubjectID { get; set; }
    public string SubjectDescription { get; set; }
    public string SubjectType { get; set; }
    public DateTime EnrolledOn { get; set; }
}

public class EnrollSubjectsRequest
{
    [Required]
    public int StudentID { get; set; }

    [Required, MinLength(1)]
    public List<int> SubjectIDs { get; set; } = [];
}

// ============================================================
// ASSESSMENT TYPE (lookup — read-only)
// ============================================================

public class AssessmentTypeDto
{
    public byte AssessmentTypeID { get; set; }
    public string Code { get; set; }
    public string DisplayName { get; set; }
    public short SortOrder { get; set; }
}

// ============================================================
// ASSESSMENT STATUS (lookup — read-only)
// ============================================================

public class AssessmentStatusDto
{
    public byte AssessmentStatusID { get; set; }
    public string Code { get; set; }
    public string DisplayName { get; set; }
    public short SortOrder { get; set; }
}

// ============================================================
// ASSESSMENT
// ============================================================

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

    public DateOnly AssessmentDate { get; set; }
    public DateOnly? DueDate { get; set; }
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

public class CreateAssessmentDto
{
    [Required, StringLength(100)]
    public string AssessmentName { get; set; }

    [Required]
    public byte AssessmentTypeID { get; set; }

    public byte AssessmentStatusID { get; set; } = 1;   // Draft

    [Required]
    public DateOnly AssessmentDate { get; set; }

    public DateOnly? DueDate { get; set; }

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

// ============================================================
// ASSESSMENT RESULT
// ============================================================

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

public class CreateAssessmentResultDto
{
    [Required]
    public int AssessmentID { get; set; }

    [Required]
    public int StudentID { get; set; }

    [Range(0, 1000)]
    public decimal? Mark { get; set; }
}

// ============================================================
// TIMETABLE
// ============================================================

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