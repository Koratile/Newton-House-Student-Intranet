#nullable disable
using NewtonHouse.Core.Data;
using System;
using System.ComponentModel.DataAnnotations;

namespace NewtonHouse.Core.Dtos.Assessment;

public class CreateAssessmentDto
{
    [Required(ErrorMessage = "Assessment name is required.")]
    [StringLength(100, MinimumLength = 2)]
    [Display(Name = "Assessment Name")]
    public string AssessmentName { get; set; }

    [Required]
    [Display(Name = "Assessment Date")]
    [DataType(DataType.Date)]
    public DateOnly AssessmentDate { get; set; }

    [Display(Name = "Due Date")]
    [DataType(DataType.Date)]
    public DateOnly? DueDate { get; set; }

    [Range(0.01, 1000)]
    [Display(Name = "Total Marks")]
    public decimal TotalMarks { get; set; } = 100;

    [Required]
    [Display(Name = "Assessment Type")]
    public Assessments AssessmentType { get; set; }

    [Display(Name = "Status")]
    public AssessmentStatus AssessmentStatus { get; set; } = AssessmentStatus.Published;

    [Required]
    [Display(Name = "Subject")]
    public int SubjectID { get; set; }

    [Required]
    [Display(Name = "Grade")]
    public int GradeID { get; set; }
}