#nullable disable
using NewtonHouse.Core.Data;
using System.ComponentModel.DataAnnotations;

namespace NewtonHouse.Core.Dtos.Staff;

public class UpdateStaffDto
{
    [Required] public int StaffID { get; set; }
    [Required] public int UserID { get; set; }

    [Required, StringLength(100, MinimumLength = 2)] public string Firstname { get; set; }
    [Required, StringLength(100, MinimumLength = 2)] public string Lastname { get; set; }
    [Required, EmailAddress, StringLength(150)] public string Email { get; set; }

    [Phone, StringLength(20)]
    [Display(Name = "Contact Number")]
    public string ContactNumber { get; set; }

    [Required]
    [Display(Name = "Job Role")]
    public StaffMembers JobRole { get; set; }
}