using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace NewtonHouse.Controllers;

[Authorize]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public class SessionController : Controller
{
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult KeepAlive() => NoContent();
}
