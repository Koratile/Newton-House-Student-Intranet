#nullable disable
using System;
using System.ComponentModel.DataAnnotations;

namespace NewtonHouse.Core.Dtos.Student;

public class UpdateStudentDto
{
    [Required] public int StudentID { get; set; }
    [Required] public int UserID { get; set; }

    [Required, StringLength(100, MinimumLength = 2)] 
    public string Firstname { get; set; }
    [Required, StringLength(100, MinimumLength = 2)] 
    public string Lastname { get; set; }
    [Required, EmailAddress, StringLength(150)] 
    public string Email { get; set; }

    [Required, DataType(DataType.Date)] 
    public DateOnly DOB { get; set; }
    [Required, DataType(DataType.Date)] 
    public DateOnly EnrolmentDate { get; set; }
    [Required] public int GradeID { get; set; }
}