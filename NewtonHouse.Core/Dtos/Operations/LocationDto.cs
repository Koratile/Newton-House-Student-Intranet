#nullable disable
using NewtonHouse;

namespace NewtonHouse.Core.Dtos.Operations;

public class LocationDto
{
    public int LocationID { get; set; }
    public string LocationName { get; set; }
    public string LocationType { get; set; }
    public string MapURL { get; set; }
}

public class CreateLocationDto
{
    public string LocationName { get; set; }
    public string LocationType { get; set; }
    public string MapURL { get; set; }
}