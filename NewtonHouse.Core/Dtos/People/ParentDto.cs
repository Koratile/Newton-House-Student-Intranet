#nullable disable
using NewtonHouse;

namespace NewtonHouse.Core.Dtos.People;

public class ParentDto
{
    public int ParentID { get; set; }
    public int UserID { get; set; }
    public string Firstname { get; set; }
    public string Lastname { get; set; }
    public string Fullname { get; set; }
    public string Email { get; set; }
    public string Relationship { get; set; }
    public string ContactNumber { get; set; }
    public string Address { get; set; }
    public int ChildCount { get; set; }
    public bool IsActive { get; set; }
}

public class CreateParentDto
{
    public string Firstname { get; set; }
    public string Lastname { get; set; }
    public string Email { get; set; }
    public string Username { get; set; }
    public string Password { get; set; }
    public string Relationship { get; set; }
    public string ContactNumber { get; set; }
    public string Address { get; set; }
}

public class UpdateParentDto
{
    public int ParentID { get; set; }
    public string Firstname { get; set; }
    public string Lastname { get; set; }
    public string Email { get; set; }
    public string Relationship { get; set; }
    public string ContactNumber { get; set; }
    public string Address { get; set; }
}