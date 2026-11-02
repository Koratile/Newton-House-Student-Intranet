#nullable disable
namespace NewtonHouse.Core.Dtos.Location;

// No TransportRoute entity in DB — this is a view-model / external feed DTO.
public class TransportRouteDto
{
    public string RouteName { get; set; }
    public string DriverName { get; set; }
    public string DriverPhone { get; set; }
    public string ETA { get; set; }
    public string Status { get; set; }   // "On Time", "Delayed"
}