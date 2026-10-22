#nullable disable
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NewtonHouse.Core.Dtos.Common;
using NewtonHouse.Core.Dtos.Location;

namespace NewtonHouse.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TransportController : ControllerBase
{
    // GET: api/transport/routes
    [HttpGet("routes")]
    public ActionResult<ApiResponse<IEnumerable<TransportRouteDto>>> GetRoutes()
    {
        // Mock data to fulfill the client brief (Section 15) for the EXPO demo.
        // In a future phase, this would query a `BusRoute` table.
        var routes = new List<TransportRouteDto>
        {
            new() { RouteName = "Route A - North Suburbs", DriverName = "Mr. Smith", DriverPhone = "082 123 4567", ETA = "15:30", Status = "On Time" },
            new() { RouteName = "Route B - South Suburbs", DriverName = "Mrs. Jones", DriverPhone = "083 765 4321", ETA = "15:45", Status = "Delayed (Traffic)" },
            new() { RouteName = "Route C - East Suburbs", DriverName = "Mr. Brown", DriverPhone = "084 555 1234", ETA = "15:30", Status = "On Time" }
        };

        return Ok(ApiResponse<IEnumerable<TransportRouteDto>>.Ok(routes, "Transport routes retrieved."));
    }
}
