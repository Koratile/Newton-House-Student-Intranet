#nullable disable
using System.ComponentModel.DataAnnotations;
using NewtonHouse.Core.Data;

namespace NewtonHouse.Core.Dtos.Staff;

public class TeacherContactDto
{
    [Display(Name = "Staff ID")]
    public int StaffID { get; set; }

    [Display(Name = "Full Name")]
    public string Fullname { get; set; }

    [Display(Name = "Job Role")]
    public StaffMembers JobRole { get; set; }

    [Display(Name = "Email")]
    [DataType(DataType.EmailAddress)]
    public string Email { get; set; }

    [Display(Name = "Contact Number")]
    [DataType(DataType.PhoneNumber)]
    public string ContactNumber { get; set; }

    [Display(Name = "Class Teacher Of")]
    public List<string> ClassTeacherOf { get; set; } = new();

    [Display(Name = "Subjects Taught")]
    public List<string> SubjectsTaught { get; set; } = new();
}