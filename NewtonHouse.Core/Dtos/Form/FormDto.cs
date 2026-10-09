#nullable disable
using NewtonHouse.Core.Data;
using System.ComponentModel.DataAnnotations;

namespace NewtonHouse.Core.Dtos.Form;

public class FormDto
{
    [Display(Name = "Form ID")]
    public int FormID { get; set; }

    [Display(Name = "Form Content")]
    public string DigitalForm { get; set; }

    [Display(Name = "Form Type")]
    public Forms FormType { get; set; }

    [Display(Name = "Times Signed")]
    public int SignedCount { get; set; }
}