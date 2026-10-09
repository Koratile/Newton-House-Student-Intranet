#nullable disable
using System.ComponentModel.DataAnnotations;

namespace NewtonHouse.Core.Dtos.SignedForm;

public class CreateSignedFormDto
{
    [Required]
    [Display(Name = "Form")]
    public int FormID { get; set; }

    [Required]
    [Display(Name = "Student")]
    public int StudentID { get; set; }

    [Required]
    [Display(Name = "Parent")]
    public int ParentID { get; set; }

    [StringLength(300)]
    [Display(Name = "File Reference")]
    public string FileReference { get; set; }
}