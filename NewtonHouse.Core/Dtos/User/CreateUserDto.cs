#nullable disable
using NewtonHouse.Core.Data;
using System.ComponentModel.DataAnnotations;

namespace NewtonHouse.Core.Dtos.User;

public class CreateUserDto
{
    [Required]
    [StringLength(100, MinimumLength = 3)]
    [Display(Name = "Username")]
    public string Username { get; set; }

    [Required]
    [StringLength(100, MinimumLength = 8,
        ErrorMessage = "Password must be at least 8 characters.")]
    [DataType(DataType.Password)]
    [Display(Name = "Password")]
    public string Password { get; set; }

    [Required, StringLength(100, MinimumLength = 2)]
    public string Firstname { get; set; }

    [Required, StringLength(100, MinimumLength = 2)]
    public string Lastname { get; set; }

    [EmailAddress]
    [StringLength(150)]
    [Display(Name = "Email Address")]
    public string Email { get; set; }

    [Required]
    [Display(Name = "Role")]
    public UserRoles UserRole { get; set; }
}