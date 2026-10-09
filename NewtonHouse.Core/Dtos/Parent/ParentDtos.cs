#nullable disable
using NewtonHouse.Core.Data;
using System.ComponentModel.DataAnnotations;

namespace NewtonHouse.Core.Dtos.Parent;

public class ParentDto
{
    [Display(Name = "Parent ID")]
    public int ParentID { get; set; }

    [Display(Name = "User ID")]
    public int UserID { get; set; }

    [Display(Name = "Full Name")]
    public string Fullname { get; set; }

    [Display(Name = "Email Address")]
    [DataType(DataType.EmailAddress)]
    public string Email { get; set; }

    [Display(Name = "Contact Number")]
    [DataType(DataType.PhoneNumber)]
    public string ContactNumber { get; set; }

    [Display(Name = "Address")]
    public string Address { get; set; }

    [Display(Name = "Relationship to Student")]
    public Relationships Relationship { get; set; }

    [Display(Name = "Number of Children")]
    public int ChildCount { get; set; }
}