using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NewtonHouse.Core.Clients;
using NewtonHouse.Core.Dtos.Consent;
using System.Net.Http.Json;
using NewtonHouse.Core.Dtos.Common;

namespace NewtonHouse.Controllers;

[Authorize]
public class ConsentController : Controller
{
    private readonly ApiClient _api;
    private readonly ILogger<ConsentController> _logger;

    public ConsentController(ApiClient api, ILogger<ConsentController> logger)
    {
        _api = api;
        _logger = logger;
    }

    // Parents/students get their own child; staff can pass ?studentId=
    private async Task<int?> ResolveStudentIdAsync(int? requested)
    {
        if (User.IsInRole("Admin") || User.IsInRole("Teacher") || User.IsInRole("HeadOfDepartment"))
            return requested;

        var userIdStr = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (!int.TryParse(userIdStr, out var userId)) return null;

        if (User.IsInRole("Student")) return await _api.GetAsync<int?>($"api/people/students/by-user/{userId}");
        if (User.IsInRole("Parent")) return requested ?? await _api.GetAsync<int?>($"api/people/students/by-parent-user/{userId}");
        return null;
    }

    // GET: /Consent?consent=medical-consent  (studentId optional)
    public async Task<IActionResult> Index(int? studentId, string? consent)
    {
        ViewBag.Consent = consent;
        var id = await ResolveStudentIdAsync(studentId);
        ViewBag.StudentId = id ?? 0;

        if (id is null or 0)
        {
            return View(new List<ConsentCurrentDto>());
        }

        try
        {
            // ApiClient.GetAsync already returns the Data property (List<ConsentCurrentDto>)
            var consents = await _api.GetAsync<List<ConsentCurrentDto>>($"api/consent/student/{id}");
            return View(consents ?? new List<ConsentCurrentDto>());
        }
        catch (HttpRequestException)
        {
            TempData["Error"] = "Could not load forms from the server.";
            return View(new List<ConsentCurrentDto>());
        }
    }

    // POST: /Forms/Sign
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Sign(SignConsentRequest request, string? consent)
    {
        try
        {
            // ApiClient.PostAsync returns the Data property (ConsentReceiptDto now)
            var receipt = await _api.PostAsync<SignConsentRequest, ConsentReceiptDto>(
                "api/consent/sign", request);

            if (receipt is not null)
            {
                TempData["Success"] = "Form signed and saved successfully.";
                // Optional: keep the receipt ID so the next page can offer a PDF download
                TempData["LastReceiptId"] = receipt.ConsentID;
            }
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Signing consent for student {StudentId} failed.", request.StudentID);
            // Show the API's exact message (e.g., "Parent profile not found.")
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Index), new { studentId = request.StudentID, consent });
    }
}
