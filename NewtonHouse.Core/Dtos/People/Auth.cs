namespace NewtonHouse.Core.DTOs.Users;

// Maps to AppUser entity
public class AppUserDto
{
    public int UserID { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Firstname { get; set; } = string.Empty;
    public string Lastname { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;      // computed column
    public string Email { get; set; } = string.Empty;
    public string UserRole { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public DateTime DateCreated { get; set; }
    public DateTime? ModifiedAt { get; set; }
}

public class CreateAppUserDto
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;      // raw, hashed server-side
    public string Firstname { get; set; } = string.Empty;
    public string Lastname { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string UserRole { get; set; } = string.Empty;
}

public class UpdateAppUserDto
{
    public string Firstname { get; set; } = string.Empty;
    public string Lastname { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string UserRole { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}

public class ChangePasswordDto
{
    public string CurrentPassword { get; set; } = string.Empty;
    public string NewPassword { get; set; } = string.Empty;
}

public class LoginDto
{
    public string UsernameOrEmail { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public class AuthResultDto
{
    public AppUserDto User { get; set; } = null!;
    public string Token { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
}