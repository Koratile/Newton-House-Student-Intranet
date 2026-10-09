#nullable disable
using NewtonHouse.Core.Data;
using System;
using System.ComponentModel.DataAnnotations;

namespace NewtonHouse.Core.Dtos.Media;

public class CreateMediaDto
{
    [StringLength(300)]
    [Display(Name = "Description")]
    public string Description { get; set; }

    [Required]
    [StringLength(500)]
    [Url]
    [Display(Name = "File URL")]
    public string FileURL { get; set; }

    [Required]
    [Display(Name = "Media Type")]
    public MediaTypes MediaType { get; set; }      

    [Display(Name = "Event Date")]
    [DataType(DataType.Date)]
    public DateOnly? EventDate { get; set; }

    [Display(Name = "Grade")]
    public int? GradeID { get; set; }
}