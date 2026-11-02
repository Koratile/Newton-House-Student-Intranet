#nullable disable
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NewtonHouse.Core.Clients;
using NewtonHouse.Core.Dtos.Dashboard;

namespace NewtonHouse.Controllers;

[Authorize]
public class DashboardController(ApiClient _api, ILogger<DashboardController> logger) : Controller
{
    private readonly ApiClient _api = _api;
    private readonly ILogger<DashboardController> _logger = logger;

    public async Task<IActionResult> Index()
    {
        // Bypass API for Parents
        if (User.IsInRole("Parent"))
        {
            return View("Parent", new DashboardStatsDto());
        }

        try
        {
            var stats = await _api.GetAsync<DashboardStatsDto>("api/dashboard/stats");
            if (stats == null) return View("Error");

            if (User.IsInRole("Admin")) return View("Admin", stats);
            if (User.IsInRole("HeadOfDepartment")) return View("HOD", stats);
            if (User.IsInRole("Teacher")) return View("Teacher", stats);
            if (User.IsInRole("Student")) return View("Student", stats);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Failed to load dashboard stats from API");
            TempData["Error"] = "Could not load dashboard statistics from the server.";

            // Fallback: Render an empty view for the respective role instead of crashing
            if (User.IsInRole("Admin")) return View("Admin", new DashboardStatsDto());
            if (User.IsInRole("HeadOfDepartment")) return View("HOD", new DashboardStatsDto());
            if (User.IsInRole("Teacher")) return View("Teacher", new DashboardStatsDto());
            if (User.IsInRole("Student")) return View("Student", new DashboardStatsDto());

            return View("Error");
        }

        return RedirectToAction("Index", "Login");
    }
}