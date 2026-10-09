#nullable disable
using NewtonHouse.Core.Data;
using System.ComponentModel.DataAnnotations;

namespace NewtonHouse.Core.Dtos.Parent;

public class CreateParentDto
{
    [Required, StringLength(100, MinimumLength = 2)] public string Firstname { get; set; }
    [Required, StringLength(100, MinimumLength = 2)] public string Lastname { get; set; }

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

    [StringLength(250)]
    [Display(Name = "Address")]
    public string Address { get; set; }

    [Required]
    [Display(Name = "Relationship to Student")]
    public Relationships Relationship { get; set; }
}