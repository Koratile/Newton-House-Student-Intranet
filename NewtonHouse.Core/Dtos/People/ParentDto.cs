#nullable disable
using NewtonHouse;

namespace NewtonHouse.Core.Dtos.People;

public class ParentAddressDto
{
    public int AddressID { get; set; }
    public string AddressType { get; set; }
    public string Line1 { get; set; }
    public string Line2 { get; set; }
    public string Suburb { get; set; }
    public string City { get; set; }
    public string Province { get; set; }
    public string PostalCode { get; set; }
    public string Country { get; set; }
    public bool IsPrimary { get; set; }
}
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
    public List<ParentAddressDto> Addresses { get; set; } = new();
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
    public ParentAddressDto PrimaryAddress { get; set; }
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