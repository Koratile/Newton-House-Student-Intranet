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
        f(!ModelState.IsValid) return View(model);

        // FIXED: Map NoticeDto to CreateNoticeDto
        var createDto = new CreateNoticeDto
        {
            NoticeName = model.NoticeName,
            NoticeType = model.NoticeType,
            Description = model.Description,
            IsPinned = model.IsPinned
        };

        try
        {
            await _api.PostAsync<CreateNoticeDto, object>("api/operations/notices", createDto);
            TempData["Success"] = "Notice created successfully.";
            return RedirectToAction(nameof(Notices)); // Redirect to the list
        }
        catch (HttpRequestException ex)
        {
            ModelState.AddModelError("", "Failed to create notice: " + ex.Message);
            return View(model);
        }
    }

    // ==========================================
    // STATIC PAGES
    // ==========================================
    public IActionResult Consents() => View();
    public IActionResult Maps() => View();

    // GET /Operations/Gallery?section=sports
    public async Task<IActionResult> Gallery(string? section)
    {
        ViewBag.Section = section;
        try
        {
            var media = await _api.GetAsync<List<NewtonHouse.Core.Dtos.Media.MediaDto>>("api/operations") ?? [];
            return View(media);
        }
        catch (HttpRequestException)
        {
            TempData["Error"] = "The gallery could not be loaded. Please refresh the page.";
            return View(new List<NewtonHouse.Core.Dtos.Media.MediaDto>());
        }
    }

    // POST /Operations/UploadMedia — add an item to the gallery by URL
    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Admin,Teacher")]
    public async Task<IActionResult> UploadMedia(NewtonHouse.Core.Dtos.Media.CreateMediaDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.FileURL) || string.IsNullOrWhiteSpace(dto.Description))
        {
            TempData["Error"] = "Please enter a description and a file URL.";
            return RedirectToAction(nameof(Gallery));
        }

        try
        {
            await _api.PostAsync<NewtonHouse.Core.Dtos.Media.CreateMediaDto, NewtonHouse.Core.Dtos.Media.MediaDto>("api/operations", dto);
            TempData["Success"] = "Media added to the gallery.";
        }
        catch (HttpRequestException)
        {
            TempData["Error"] = "The media could not be saved. Please check the URL and try again.";
        }
        return RedirectToAction(nameof(Gallery));
    }

    // GET /Operations/MediaDetails/5 — one gallery item
    public async Task<IActionResult> MediaDetails(int id)
    {
        try
        {
            var media = await _api.GetAsync<NewtonHouse.Core.Dtos.Media.MediaDto>($"api/operations/{id}");
            return media is null ? NotFound() : View(media);
        }
        catch (HttpRequestException)
        {
            return NotFound();
        }
    }
}