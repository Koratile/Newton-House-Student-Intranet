#nullable disable
using NewtonHouse.Core.Data;
using System.ComponentModel.DataAnnotations;

namespace NewtonHouse.Core.Dtos.Grade;

public class GradeDto
{
    [Display(Name = "Grade ID")]
    public int GradeID { get; set; }

    [Display(Name = "Grade Level")]
    public Grades GradeLevel { get; set; }

    [Display(Name = "Class Symbol")]
    public ClassSymbols ClassSymbol { get; set; }

    [Display(Name = "Class Teacher")]
    public string ClassTeacherName { get; set; }

    [Display(Name = "Class Teacher ID")]
    public int? ClassTeacherStaffID { get; set; }

    [Display(Name = "Number of Students")]
    public int StudentCount { get; set; }
}