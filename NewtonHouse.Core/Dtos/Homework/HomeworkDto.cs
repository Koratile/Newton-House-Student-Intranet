#nullable disable
using System;
using System.ComponentModel.DataAnnotations;

namespace NewtonHouse.Core.Dtos.Homework;

public class HomeworkDto
{
    [Display(Name = "Homework ID")]
    public int HomeworkID { get; set; }

    [Display(Name = "Subject ID")]
    public int SubjectID { get; set; }

    [Display(Name = "Subject")]
    public string SubjectName { get; set; }

    [Display(Name = "Grade ID")]
    public int GradeID { get; set; }

    [Display(Name = "Grade")]
    public string GradeName { get; set; }

    [Display(Name = "Title")]
    public string Title { get; set; }

    [Display(Name = "Description")]
    public string Description { get; set; }

    [Display(Name = "Due Date")]
    [DataType(DataType.Date)]
    public DateOnly DueDate { get; set; }

    [Display(Name = "Overdue")]
    public bool IsOverdue => DueDate < DateOnly.FromDateTime(DateTime.Today);
}