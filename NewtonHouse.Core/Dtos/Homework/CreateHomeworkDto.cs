#nullable disable
using System;
using System.ComponentModel.DataAnnotations;

namespace NewtonHouse.Core.Dtos.Homework;

public class CreateHomeworkDto
{
    [Required]
    [Display(Name = "Subject")]
    public int SubjectID { get; set; }

    [Required]
    [Display(Name = "Grade")]
    public int GradeID { get; set; }

    [Required]
    [StringLength(200, MinimumLength = 2)]
    [Display(Name = "Title")]
    public string Title { get; set; }

    [StringLength(2000)]
    [Display(Name = "Description")]
    public string Description { get; set; }

    [Required]
    [Display(Name = "Due Date")]
    [DataType(DataType.Date)]
    public DateOnly DueDate { get; set; }
}