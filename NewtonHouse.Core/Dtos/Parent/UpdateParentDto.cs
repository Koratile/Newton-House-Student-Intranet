#nullable disable
using NewtonHouse.Core.Data;
using System.ComponentModel.DataAnnotations;

namespace NewtonHouse.Core.Dtos.Parent;

public class UpdateParentDto
{
    [Required] public int ParentID { get; set; }
    [Required] public int UserID { get; set; }

    [Required, StringLength(100, MinimumLength = 2)] public string Firstname { get; set; }
    [Required, StringLength(100, MinimumLength = 2)] public string Lastname { get; set; }
    [Required, EmailAddress, StringLength(150)] public string Email { get; set; }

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