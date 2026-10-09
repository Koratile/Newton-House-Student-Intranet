#nullable disable
using NewtonHouse.Core.Data;
using System.ComponentModel.DataAnnotations;

namespace NewtonHouse.Core.Dtos.Subject;

public class UpdateSubjectDto
{
    [Required]
    [Display(Name = "Subject ID")]
    public int SubjectID { get; set; }

    [Required]
    [Display(Name = "Subject Type")]
    public Subjects SubjectType { get; set; }

    [StringLength(500)]
    [Display(Name = "Description")]
    public string Description { get; set; }
}