using Microsoft.AspNetCore.Mvc;
using NewtonHouse.Core.Clients;
using NewtonHouse.Core.Dtos.Consent;

namespace NewtonHouse.Controllers;

public class ConsentController(ApiClient api, ILogger<ConsentController> logger) : Controller
{
    private readonly ApiClient _api = api;
    private readonly ILogger<ConsentController> _logger = logger;

    private async Task<int?> ResolveStudentIdAsync(int? requested)
    {
        if (User.IsInRole("Admin") || User.IsInRole("Teacher") || User.IsInRole("HeadOfDepartment"))
            return requested;

        var userIdStr = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (!int.TryParse(userIdStr, out var userId)) return null;

        try
        {
            if (User.IsInRole("Student")) return await _api.GetAsync<int?>($"api/people/students/by-user/{userId}");
            if (User.IsInRole("Parent")) return requested ?? await _api.GetAsync<int?>($"api/people/students/by-parent-user/{userId}");
        }
        catch (HttpRequestException ex)
        {
            _logger.LogWarning(ex, "Could not resolve student ID for user {UserId}", userId);
        }

        return null;
    }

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
            // FIX: Use `id` (resolved student ID), not the raw `studentId` param
            var consents = await _api.GetAsync<List<ConsentCurrentDto>>($"api/consents/student/{id}");
            return View(consents ?? []);
        }
        catch (HttpRequestException)
        {
            TempData["Error"] = "Could not load forms from the server.";
            return RedirectToAction(nameof(Index), new { studentId });
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Sign(SignConsentRequest request, string? consent)
    {
        try
        {
            var receipt = await _api.PostAsync<SignConsentRequest, ConsentReceiptDto>(
                "api/consent/sign", request);

            if (receipt is not null)
            {
                TempData["Success"] = "Form signed and saved successfully.";
                TempData["LastReceiptId"] = receipt.ConsentID;
            }
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Signing consent for student {StudentId} failed.", request.StudentID);
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Index), new { studentId = request.StudentID, consent });
    }
}