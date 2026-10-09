#nullable disable
using NewtonHouse.Core.Data;
using System;
using System.ComponentModel.DataAnnotations;

namespace NewtonHouse.Core.Dtos.Media;

public class MediaDto
{
    [Display(Name = "Media ID")]
    public int MediaID { get; set; }

    [Display(Name = "Description")]
    public string Description { get; set; }

    [Display(Name = "File URL")]
    [DataType(DataType.Url)]
    public string FileURL { get; set; }

    [Display(Name = "Media Type")]
    public MediaTypes MediaType { get; set; }      

    [Display(Name = "Event Date")]
    [DataType(DataType.Date)]
    public DateOnly? EventDate { get; set; }

    [Display(Name = "Grade ID")]
    public int? GradeID { get; set; }

    [Display(Name = "Grade")]
    public string GradeName { get; set; }
}