using System.ComponentModel.DataAnnotations;

namespace NewtonHouse.ViewModels;

public class LoginViewModel
{
    [Required(ErrorMessage = "Please enter your username.")]
    [StringLength(100, ErrorMessage = "Usernames can be at most 100 characters.")]
    [RegularExpression(@"^[A-Za-z0-9._@\-]+$", ErrorMessage = "Usernames can only contain letters, numbers and . _ @ -")]
    [Display(Name = "Username")]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please enter your password.")]
    [StringLength(128, ErrorMessage = "Passwords can be at most 128 characters.")]
    [DataType(DataType.Password)]
    [Display(Name = "Password")]
    public string Password { get; set; } = string.Empty;

    [StringLength(2048)]
    public string? ReturnUrl { get; set; }
}
