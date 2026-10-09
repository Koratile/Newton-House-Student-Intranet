#nullable disable
using NewtonHouse.Core.Data;
using System.ComponentModel.DataAnnotations;

namespace NewtonHouse.Core.Dtos.Grade;

public class UpdateGradeDto
{
    [Required]
    [Display(Name = "Grade ID")]
    public int GradeID { get; set; }

    [Required]
    [Display(Name = "Grade Level")]
    public Grades GradeLevel { get; set; }

    [Required]
    [Display(Name = "Class Symbol")]
    public ClassSymbols ClassSymbol { get; set; }

    [Display(Name = "Class Teacher")]
    public int? ClassTeacherStaffID { get; set; }
}