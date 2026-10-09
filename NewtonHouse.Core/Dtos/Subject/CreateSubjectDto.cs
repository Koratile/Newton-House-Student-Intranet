#nullable disable
using NewtonHouse.Core.Data;
using System.ComponentModel.DataAnnotations;

namespace NewtonHouse.Core.Dtos.Subject;

public class CreateSubjectDto
{
    [Required]
    [Display(Name = "Subject Type")]
    public Subjects SubjectType { get; set; }

    [StringLength(500)]
    [Display(Name = "Description")]
    public string Description { get; set; }
}