#nullable disable
using NewtonHouse.Core.Data;
using System.ComponentModel.DataAnnotations;

namespace NewtonHouse.Core.Dtos.Staff;

public class CreateStaffDto
{
    [Required, StringLength(100, MinimumLength = 2)]
    public string Firstname { get; set; }

    [Required, StringLength(100, MinimumLength = 2)]
    public string Lastname { get; set; }

    [Required, EmailAddress, StringLength(150)]
    [Display(Name = "Email Address")]
    public string Email { get; set; }

    [Required, StringLength(100, MinimumLength = 3)]
    public string Username { get; set; }

    [Required, StringLength(100, MinimumLength = 8)]
    [DataType(DataType.Password)]
    public string Password { get; set; }

    [Phone, StringLength(20)]
    [Display(Name = "Contact Number")]
    public string ContactNumber { get; set; }

    [Required]
    [Display(Name = "Job Role")]
    public StaffMembers JobRole { get; set; }
}