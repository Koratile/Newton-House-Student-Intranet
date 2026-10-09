#nullable disable
using NewtonHouse.Core.Data;
using System;
using System.ComponentModel.DataAnnotations;

namespace NewtonHouse.Core.Dtos.Assessment;

public class AssessmentDto
{
    [Display(Name = "Assessment ID")]
    public int AssessmentID { get; set; }

    [Display(Name = "Assessment Name")]
    public string AssessmentName { get; set; }

    [Display(Name = "Assessment Date")]
    [DataType(DataType.Date)]
    public DateOnly AssessmentDate { get; set; }

    [Display(Name = "Due Date")]
    [DataType(DataType.Date)]
    public DateOnly? DueDate { get; set; }

    [Display(Name = "Total Marks")]
    public decimal TotalMarks { get; set; }

    [Display(Name = "Assessment Type")]
    public Assessments AssessmentType { get; set; }

    [Display(Name = "Status")]
    public AssessmentStatus? AssessmentStatus { get; set; }

    [Display(Name = "Subject ID")]
    public int SubjectID { get; set; }

    [Display(Name = "Subject")]
    public Subjects Subject { get; set; }

    [Display(Name = "Grade ID")]
    public int GradeID { get; set; }

    [Display(Name = "Grade")]
    public string GradeName { get; set; }

    [Display(Name = "Created By")]
    public string CreatedByName { get; set; }

    // per-student results attached to this assessment
    public List<AssessmentResultDto> Results { get; set; } = new();
}

public class AssessmentResultDto
{
    [Display(Name = "Result ID")]
    public int ResultID { get; set; }

    [Display(Name = "Student ID")]
    public int StudentID { get; set; }

    [Display(Name = "Student")]
    public string StudentName { get; set; }

    [Display(Name = "Mark")]
    public decimal? Mark { get; set; }

    [Display(Name = "Percentage")]
    [DisplayFormat(DataFormatString = "{0:0.0}%")]
    public decimal? Percentage => Mark.HasValue && TotalMarks > 0
        ? Math.Round(Mark.Value / TotalMarks * 100, 1)
        : null;

    // helper set by the parent assessment
    [Display(Name = "Total Marks")]
    public decimal TotalMarks { get; set; }
}