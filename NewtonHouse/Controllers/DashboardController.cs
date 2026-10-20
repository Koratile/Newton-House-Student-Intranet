#nullable disable
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NewtonHouse.Core.Clients;
using NewtonHouse.Core.Dtos.Dashboard;
using NewtonHouse.ViewModels; // Adjust if your DTOs are elsewhere

namespace NewtonHouse.Controllers;

[Authorize]
public class DashboardController(ApiClient _api) : Controller
{
    public async Task<IActionResult> Index()
    {
        var stats = await _api.GetAsync<DashboardStatsDto>("api/dashboard/stats");

        if (stats == null) return View("Error");

        // Route to the correct dashboard view based on role
        if (User.IsInRole("Admin")) return View("Admin", stats);
        if (User.IsInRole("Teacher")) return View("Teacher", stats);
        if (User.IsInRole("Student")) return View("Student", stats);
        if (User.IsInRole("Parent")) return View("Parent", stats);

        return RedirectToAction("Index", "Home");
    }
}