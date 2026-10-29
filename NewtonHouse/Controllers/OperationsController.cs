#nullable disable
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NewtonHouse.Core.Clients;
using NewtonHouse.Core.Dtos.Consent;
using NewtonHouse.Core.Dtos.Media;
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
    public IActionResult CreateNotice() => View(new CreateNoticeDto());

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Admin,Teacher,HeadOfDepartment")]
    public async Task<IActionResult> CreateNotice(CreateNoticeDto model)
    {
        if (!ModelState.IsValid) return View(model);

        try
        {
            await _api.PostAsync<CreateNoticeDto, object>("api/operations/notices", model);
            TempData["Success"] = "Notice created successfully.";
            return RedirectToAction(nameof(Notices));
        }
        catch (HttpRequestException ex)
        {
            ModelState.AddModelError("", "Failed to create notice: " + ex.Message);
            return View(model);
        }
    }

    // ==========================================
    // CONSENTS (FORMS)
    // ==========================================
    [HttpGet]
    public async Task<IActionResult> Consents()
    {
        var isParent = User.IsInRole("Parent");
        var studentId = 0;
        List<ConsentCurrentDto> currentConsents = [];

        if (isParent)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            studentId = await _api.GetAsync<int?>($"api/people/students/by-parent-user/{userId}") ?? 0;

            if (studentId > 0)
            {
                currentConsents = await _api.GetAsync<List<ConsentCurrentDto>>($"api/consent/student/{studentId}") ?? [];
            }
        }

        ViewBag.StudentId = studentId;
        ViewBag.CurrentConsents = currentConsents;
        return View(ConsentForms.All);
    }

    [HttpGet]
    [Authorize(Roles = "Parent")]
    public async Task<IActionResult> SignForm(string slug)
    {
        var form = ConsentForms.Find(slug);
        if (form == null) return NotFound();

        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var studentId = await _api.GetAsync<int?>($"api/people/students/by-parent-user/{userId}") ?? 0;

        if (studentId == 0)
        {
            TempData["Error"] = "No learner is linked to your account.";
            return RedirectToAction(nameof(Consents));
        }

        ViewBag.StudentId = studentId;
        return View(form);
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Parent")]
    public async Task<IActionResult> SubmitConsent(string slug, int studentId, Dictionary<string, string> fields, string parentSignature)
    {
        var form = ConsentForms.Find(slug);
        if (form == null) return NotFound();

        if (studentId == 0)
        {
            TempData["Error"] = "Invalid student.";
            return RedirectToAction(nameof(Consents));
        }

        var jsonFields = System.Text.Json.JsonSerializer.Serialize(fields);
        var consentTypeId = await _api.GetAsync<int>($"api/consent/type-by-code/{form.ConsentCode}");

        if (consentTypeId == 0)
        {
            TempData["Error"] = "This form is not available for signing yet.";
            return RedirectToAction(nameof(Consents));
        }

        var payload = new
        {
            studentID = studentId,
            consentTypeID = consentTypeId,
            notes = $"Signed by: {parentSignature} | Data: {jsonFields}"
        };

        try
        {
            await _api.PostAsync<object, object>("api/consent/sign", payload);
            TempData["Success"] = $"{form.Title} signed successfully!";
        }
        catch (HttpRequestException ex)
        {
            TempData["Error"] = "Could not save the consent: " + ex.Message;
        }

        return RedirectToAction(nameof(Consents));
    }

    // ==========================================
    // MAPS
    // ==========================================
    public async Task<IActionResult> Maps()
    {
        try
        {
            var locations = await _api.GetAsync<List<LocationDto>>("api/operations/locations") ?? [];
            return View(locations);
        }
        catch (HttpRequestException)
        {
            TempData["Error"] = "Could not load maps.";
            return View(new List<LocationDto>());
        }
    }

    // ==========================================
    // GALLERY
    // ==========================================
    public async Task<IActionResult> Gallery(string section)
    {
        ViewBag.Section = section;
        try
        {
            var media = await _api.GetAsync<List<MediaDto>>("api/operations") ?? [];
            return View(media);
        }
        catch (HttpRequestException)
        {
            TempData["Error"] = "The gallery could not be loaded. Please refresh the page.";
            return View(new List<MediaDto>());
        }
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Admin,Teacher,HeadOfDepartment")]
    public async Task<IActionResult> UploadMedia(CreateMediaDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.FileURL) || string.IsNullOrWhiteSpace(dto.Description))
        {
            TempData["Error"] = "Please enter a description and a file URL.";
            return RedirectToAction(nameof(Gallery));
        }

        var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (int.TryParse(userIdStr, out var userId))
        {
            var staffId = await _api.GetAsync<int?>($"api/people/staff/by-user/{userId}");
            dto.UploadedByStaffID = staffId;
        }

        try
        {
            await _api.PostAsync<CreateMediaDto, MediaDto>("api/operations", dto);
            TempData["Success"] = "Media added to the gallery.";
        }
        catch (HttpRequestException)
        {
            TempData["Error"] = "The media could not be saved. Please check the URL and try again.";
        }
        return RedirectToAction(nameof(Gallery));
    }

    public async Task<IActionResult> MediaDetails(int id)
    {
        try
        {
            var media = await _api.GetAsync<MediaDto>($"api/operations/{id}");
            return media is null ? NotFound() : View(media);
        }
        catch (HttpRequestException)
        {
            return NotFound();
        }
    }
}