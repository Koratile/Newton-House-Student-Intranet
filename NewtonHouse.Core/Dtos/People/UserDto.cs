#nullable disable
namespace NewtonHouse.Core.Dtos.People;

// Same shape as AppUserDto — kept for backward compatibility with existing controllers.
public class UserDto
{
    public int UserID { get; set; }
    public string Username { get; set; }
    public string Firstname { get; set; }
    public string Lastname { get; set; }
    public string FullName { get; set; }
    public string Email { get; set; }
    public string UserRole { get; set; }
    public bool IsActive { get; set; }
    public DateTime DateCreated { get; set; }
    public DateTime? ModifiedAt { get; set; }
}

public class CreateUserDto
{
    public string Username { get; set; }
    public string Password { get; set; }
    public string Firstname { get; set; }
    public string Lastname { get; set; }
    public string Email { get; set; }
    public string UserRole { get; set; }
}

public class UpdateUserDto
{
    public int UserID { get; set; }
    public string Firstname { get; set; }
    public string Lastname { get; set; }
    public string Email { get; set; }
    public string UserRole { get; set; }
    public bool IsActive { get; set; }
}