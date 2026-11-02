#nullable disable
namespace NewtonHouse.Core.Dtos.Operations;

// Maps to Location entity
public class LocationDto
{
    public int LocationID { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public string MapURL { get; set; }
}

public class CreateLocationDto
{
    public string Name { get; set; }
    public string Description { get; set; }
    public string MapURL { get; set; }
}