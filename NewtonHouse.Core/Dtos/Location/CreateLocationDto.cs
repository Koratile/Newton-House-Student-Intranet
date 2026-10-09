#nullable disable
using NewtonHouse.Core.Data;
using System.ComponentModel.DataAnnotations;

namespace NewtonHouse.Core.Dtos.Location;

public class CreateLocationDto
{
    [Required]
    [StringLength(150, MinimumLength = 2)]
    [Display(Name = "Location Name")]
    public string LocationName { get; set; }

    [StringLength(500)]
    [Url]
    [Display(Name = "Map URL")]
    public string MapURL { get; set; }

    [Required]
    [Display(Name = "Location Type")]
    public Locations LocationType { get; set; }
}