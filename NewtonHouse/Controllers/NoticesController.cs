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

    // GET: /Notices
    public async Task<IActionResult> Index()
    {
        var notices = await _api.GetAsync<List<NoticeDto>>("/api/notices")
                      ?? new List<NoticeDto>();

        return View(notices);
    }

    // GET: /Notices/Details/5
    public async Task<IActionResult> Details(int id)
    {
        var notice = await _api.GetAsync<NoticeDto>($"/api/notices/{id}");
        if (notice is null) return NotFound();
        return View(notice);
    }

    // GET: /Notices/Create
    [Authorize(Roles = "Admin,Staff")]
    public IActionResult Create()
    {
        return View(new NoticeDto());
    }

    // POST: /Notices/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,Staff")]
    public async Task<IActionResult> Create(NoticeDto model)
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

    // GET: /Notices/Edit/5
    [Authorize(Roles = "Admin,Staff")]
    public async Task<IActionResult> Edit(int id)
    {
        var notice = await _api.GetAsync<NoticeDto>($"/api/notices/{id}");
        if (notice is null) return NotFound();
        return View(notice);
    }

    // POST: /Notices/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,Staff")]
    public async Task<IActionResult> Edit(int id, NoticeDto model)
    {
        if (!ModelState.IsValid) return View(model);

        var updated = await _api.PostAsync<NoticeDto, NoticeDto>($"/api/notices/{id}", model);
        if (updated is null)
        {
            ModelState.AddModelError("", "Failed to update notice. Please try again.");
            return View(model);
        }

        TempData["Success"] = "Notice updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    // GET: /Notices/Delete/5
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteNotice(int id)
    {
        var notice = await _api.GetAsync<NoticeDto>($"/api/notices/{id}");
        if (notice is null) return NotFound();
        return View(notice);
    }

    // POST: /Notices/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        await _api.DeleteAsync($"/api/notices/{id}");

        TempData["Success"] = "Notice deleted.";
        return RedirectToAction(nameof(Index));
    }
}