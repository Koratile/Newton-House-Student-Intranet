#nullable disable
using NewtonHouse.Core.Data;
using System.ComponentModel.DataAnnotations;

namespace NewtonHouse.Core.Dtos.Staff;

public class StaffDto
{
    [Display(Name = "Staff ID")]
    public int StaffID { get; set; }

    [Display(Name = "User ID")]
    public int UserID { get; set; }

    [Display(Name = "Fullname")]
    public string Fullname { get; set; }

    [Display(Name = "Email Address")]
    [DataType(DataType.EmailAddress)]
    public string Email { get; set; }

    [Display(Name = "Contact Number")]
    [DataType(DataType.PhoneNumber)]
    public string ContactNumber { get; set; }

    [Display(Name = "Job Role")]
    public StaffMembers JobRole { get; set; }
}