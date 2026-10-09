using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using NewtonHouse.ViewModels;

namespace NewtonHouse.Controllers;

[AllowAnonymous]
[ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index() => RedirectToAction("Index", "Dashboard");

    [IgnoreAntiforgeryToken]
    public IActionResult Error()
    {
        var requestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier;
        var feature = HttpContext.Features.Get<IExceptionHandlerPathFeature>();

        if (feature?.Error is not null)
        {
            _logger.LogError(feature.Error, "Unhandled exception on {Path}. Request {RequestId}.", feature.Path, requestId);
        }

        Response.StatusCode = StatusCodes.Status500InternalServerError;
        return View(ErrorViewModel.ForStatus(500, requestId));
    }

    [HttpGet]
    [IgnoreAntiforgeryToken]
    [Route("Home/StatusCode")]
    public IActionResult StatusCodePage(int code)
    {
        var requestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier;
        var statusCode = code is >= 400 and <= 599 ? code : 500;
        Response.StatusCode = statusCode;
        return View("Error", ErrorViewModel.ForStatus(statusCode, requestId));
    }
}
