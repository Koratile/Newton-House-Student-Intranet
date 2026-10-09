#nullable disable
using NewtonHouse.Core.Data;
using System.ComponentModel.DataAnnotations;

namespace NewtonHouse.Core.Dtos.Form;

public class UpdateFormDto
{
    [Required]
    [Display(Name = "Form ID")]
    public int FormID { get; set; }

    [Required]
    [StringLength(200, MinimumLength = 2)]
    [Display(Name = "Form Content")]
    public string DigitalForm { get; set; }

    [Required]
    [Display(Name = "Form Type")]
    public Forms FormType { get; set; }
}