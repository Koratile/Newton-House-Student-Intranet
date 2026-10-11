using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NewtonHouse.Core.Clients;
using NewtonHouse.Core.Dtos.Notice;

namespace NewtonHouse.Controllers;

[Authorize]
public class NoticesController : Controller
{
    private readonly ApiClient _api;

    public NoticesController(ApiClient api)
    {
        _api = api;
    }

    // 1 - GET: /Notices
    public async Task<IActionResult> Index()
    {
        var notices = await _api.GetAsync<List<NoticeDto>>("/api/notices")
                      ?? new List<NoticeDto>();

        return View(notices);
    }

    // 2 - GET: /Notices/Details
    public async Task<IActionResult> Details(int id)
    {
        var notice = await _api.GetAsync<NoticeDto>($"/api/notices/{id}");
        if (notice is null) return NotFound();
        return View(notice);
    }

    // 3 - GET: /Notices/Create
    [Authorize(Roles = "Admin,Staff")]
    public IActionResult CreateNotice()
    {
        return View(new NoticeDto());
    }

    // 3 - POST: /Notices/CreateNotice
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,Staff")]
    public async Task<IActionResult> CreateNotice(NoticeDto model)
    {
        if (!ModelState.IsValid) return View(model);

        var created = await _api.PostAsync<NoticeDto, NoticeDto>("/api/notices", model);
        if (created is null)
        {
            ModelState.AddModelError("", "Failed to create notice. Please try again.");
            return View(model);
        }

        TempData["Success"] = "Notice created successfully.";
        return RedirectToAction(nameof(Index));
    }

    // 4 - GET: /Notices/UpdateNotice
    [Authorize(Roles = "Admin,Staff")]
    public async Task<IActionResult> UpdateNotice(int id)
    {
        var notice = await _api.GetAsync<UpdateNoticeDto>($"/api/notices/{id}");
        if (notice is null) return NotFound();
        return View(notice);
    }

    // 4 - POST: /Notices/UpdateNotice
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,Staff")]
    public async Task<IActionResult> UpdateNotice(int id, UpdateNoticeDto model)
    {
        if (!ModelState.IsValid) return View(model);

        var updated = await _api.PostAsync<UpdateNoticeDto, UpdateNoticeDto>($"/api/notices/{id}", model);
        if (updated is null)
        {
            ModelState.AddModelError("", "Failed to update notice. Please try again.");
            return View(model);
        }

        TempData["Success"] = "Notice updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    // 5 - GET: /Notices/DeleteNotice
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteNotice(int id)
    {
        var notice = await _api.GetAsync<NoticeDto>($"/api/notices/{id}");
        if (notice is null) return NotFound();
        return View(notice);
    }

    // 5 - POST: /Notices/DeleteNotice
    [HttpPost, ActionName("DeleteNotice")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        await _api.DeleteAsync($"/api/notices/{id}");

        TempData["Success"] = "Notice deleted.";
        return RedirectToAction(nameof(Index));
    }
}