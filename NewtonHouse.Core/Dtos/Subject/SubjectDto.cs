#nullable disable
using NewtonHouse.Core.Data;
using System.ComponentModel.DataAnnotations;

namespace NewtonHouse.Core.Dtos.Subject;

public class SubjectDto
{
    [Display(Name = "Subject ID")]
    public int SubjectID { get; set; }

    [Display(Name = "Subject Type")]
    public Subjects SubjectType { get; set; }

    [Display(Name = "Description")]
    public string Description { get; set; }
}