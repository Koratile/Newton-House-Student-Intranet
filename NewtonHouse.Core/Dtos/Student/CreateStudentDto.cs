#nullable disable
using System;
using System.ComponentModel.DataAnnotations;

namespace NewtonHouse.Core.Dtos.Student;

public class CreateStudentDto
{
    [Required, StringLength(100, MinimumLength = 2)]
    public string Firstname { get; set; }

    [Required, StringLength(100, MinimumLength = 2)]
    public string Lastname { get; set; }

    [Required, EmailAddress, StringLength(150)]
    [Display(Name = "Email Address")]
    public string Email { get; set; }

    [Required, StringLength(100, MinimumLength = 3)]
    [Display(Name = "Username")]
    public string Username { get; set; }

    [Required, StringLength(100, MinimumLength = 8)]
    [DataType(DataType.Password)]
    [Display(Name = "Password")]
    public string Password { get; set; }

    [Required, DataType(DataType.Date)]
    public DateOnly DOB { get; set; }

    [Required, DataType(DataType.Date)]
    public DateOnly EnrolmentDate { get; set; }

    [Required]
    public int GradeID { get; set; }
}