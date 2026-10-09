using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NewtonHouse.Core.Clients;
using NewtonHouse.Core.Dtos.Dashboard;
using NewtonHouse.Core.Security;

namespace NewtonHouse.Controllers;

[Authorize]
public class DashboardController : Controller
{
    private readonly ApiClient _api;
    private readonly ILogger<DashboardController> _logger;

    public DashboardController(ApiClient api, ILogger<DashboardController> logger)
    {
        _api = api;
        _logger = logger;
    }

    public IActionResult Index()
    {
        if (User.IsInRole(AppRoles.Admin)) return RedirectToAction(nameof(Admin));
        if (User.IsInRole(AppRoles.Teacher)) return RedirectToAction(nameof(Teacher));
        if (User.IsInRole(AppRoles.Parent)) return RedirectToAction(nameof(Parent));
        if (User.IsInRole(AppRoles.Student)) return RedirectToAction(nameof(Student));

        return RedirectToAction("AccessDenied", "Login");
    }

    [Authorize(Roles = AppRoles.Admin)]
    public async Task<IActionResult> Admin()
    {
        try
        {
            var stats = await _api.GetAsync<DashboardStatsDto>("/api/dashboard/stats")
                        ?? new DashboardStatsDto();
            return View(stats);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Could not load dashboard stats.");
            ViewData["LoadError"] = true;
            return View(new DashboardStatsDto());
        }
    }

    [Authorize(Roles = AppRoles.Staff)]
    public IActionResult Teacher() => View();

    [Authorize(Roles = AppRoles.Admin + "," + AppRoles.Parent)]
    public IActionResult Parent() => View();

    [Authorize(Roles = AppRoles.Admin + "," + AppRoles.Student)]
    public IActionResult Student() => View();
}