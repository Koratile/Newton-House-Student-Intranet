#nullable disable
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NewtonHouse.Core.Clients;
using NewtonHouse.Core.Dtos.Operations;

namespace NewtonHouse.Controllers;

[Authorize]
public class OperationsController(ApiClient _api) : Controller
{
    // ==========================================
    // NOTICES
    // ==========================================
    public async Task<IActionResult> Notices()
    {
        var notices = await _api.GetAsync<List<NoticeDto>>("api/operations/notices") ?? [];
        return View(notices);
    }

    [Authorize(Roles = "Admin,Teacher,HeadOfDepartment")]
    public IActionResult CreateNotice() => View(new NoticeDto());

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Admin,Teacher,HeadOfDepartment")]
    public async Task<IActionResult> CreateNotice(NoticeDto model)
    {
        if (!ModelState.IsValid) return View(model);
        await _api.PostAsync<NoticeDto, object>("api/operations/notices", model);
        TempData["Success"] = "Notice created.";
        return RedirectToAction(nameof(Notices));
    }

    // ==========================================
    // STATIC PAGES
    // ==========================================
    public IActionResult Consents() => View();
    public IActionResult Gallery() => View();
    public IActionResult Maps() => View();
}