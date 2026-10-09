#nullable disable
using NewtonHouse.Core.Data;
using System;
using System.ComponentModel.DataAnnotations;

namespace NewtonHouse.Core.Dtos.Student;

public class StudentDto
{
    public int StudentID { get; set; }

    [Display(Name = "User ID")]
    public int UserID { get; set; }

    [Display(Name = "Fullname")]
    public string Fullname { get; set; }

    [DataType(DataType.Date)]
    public DateOnly DOB { get; set; }

    [DataType(DataType.Date)]
    public DateOnly EnrolmentDate { get; set; }

    public int GradeID { get; set; }

    [Display(Name = "Grade")]
    public Grades? GradeLevel { get; set; }

    [Display(Name = "Class")]
    public ClassSymbols? ClassSymbol { get; set; }

    [Display(Name = "Class Teacher")]
    public string ClassTeacher { get; set; }

    [DisplayFormat(DataFormatString = "{0:0.0}%")]
    public decimal? AttendanceRate { get; set; }

    public int Age =>
        DateTime.Today.Year - DOB.Year -
        (DateTime.Today.DayOfYear < DOB.DayOfYear ? 1 : 0);
}