#nullable disable
using NewtonHouse;

namespace NewtonHouse.Core.Dtos.People;

public class StaffDto
{
    public int StaffID { get; set; }
    public int UserID { get; set; }
    public string Firstname { get; set; }
    public string Lastname { get; set; }
    public string Fullname { get; set; }
    public string Email { get; set; }
    public string JobRole { get; set; }
    public string ContactNumber { get; set; }
    public DateTime CreatedAt { get; set; }
    public bool IsActive { get; set; }
}

public class TeacherContactDto
{
    public int StaffID { get; set; }
    public string Fullname { get; set; }
    public string JobRole { get; set; }
    public string Email { get; set; }
    public string ContactNumber { get; set; }
    public List<string> ClassTeacherOf { get; set; } = new();
    public List<string> SubjectsTaught { get; set; } = new();
}

public class CreateStaffDto
{
    public string Firstname { get; set; }
    public string Lastname { get; set; }
    public string Email { get; set; }
    public string Username { get; set; }
    public string Password { get; set; }
    public string JobRole { get; set; }
    public string ContactNumber { get; set; }
}

public class UpdateStaffDto
{
    public int StaffID { get; set; }
    public string Firstname { get; set; }
    public string Lastname { get; set; }
    public string Email { get; set; }
    public string JobRole { get; set; }
    public string ContactNumber { get; set; }
}