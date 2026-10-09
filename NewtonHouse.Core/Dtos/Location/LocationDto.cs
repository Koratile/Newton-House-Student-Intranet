#nullable disable
using NewtonHouse.Core.Data;
using System.ComponentModel.DataAnnotations;

namespace NewtonHouse.Core.Dtos.Location;

public class LocationDto
{
    [Display(Name = "Location ID")]
    public int LocationID { get; set; }

    [Display(Name = "Location Name")]
    public string LocationName { get; set; }

    [Display(Name = "Map URL")]
    [DataType(DataType.Url)]
    public string MapURL { get; set; }

    [Display(Name = "Location Type")]
    public Locations LocationType { get; set; }
}