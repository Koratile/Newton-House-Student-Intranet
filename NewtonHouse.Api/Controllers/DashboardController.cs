#nullable disable
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NewtonHouse.Core.Clients;
using NewtonHouse.Core.Dtos.Dashboard;

namespace NewtonHouse.Controllers;

[Authorize]
public class DashboardController(ApiClient _api) : Controller
{
    public async Task<IActionResult> Index()
    {
        

        try
        {
            var stats = await _api.GetAsync<DashboardStatsDto>("api/dashboard/stats");
            if (stats == null) return View("Error");
            if (User.IsInRole("Parent")) return View("Parent", stats);
            if (User.IsInRole("Admin")) return View("Admin", stats);
            if (User.IsInRole("HeadOfDepartment")) return View("HOD", stats);
            if (User.IsInRole("Teacher")) return View("Teacher", stats);
            if (User.IsInRole("Student")) return View("Student", stats);
        }
        catch (HttpRequestException ex)
        {
            // If the API fails for Staff/Students, don't crash the app
            return View("Error");
        }

        return RedirectToAction("Index", "Login");
    }
}