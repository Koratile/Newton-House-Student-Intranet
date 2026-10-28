using Microsoft.AspNetCore.Mvc;
using NewtonHouse.Core.Clients;
using NewtonHouse.Core.Dtos.Consent;

namespace NewtonHouse.Controllers;

public class ConsentController(ApiClient api, ILogger<ConsentController> logger) : Controller
{
    private readonly ApiClient _api = api;
    private readonly ILogger<ConsentController> _logger = logger;

    // GET: /Forms?studentId=5
    public async Task<IActionResult> Index(int studentId)
    {
        try
        {
            // ApiClient.GetAsync already returns the Data property (List<ConsentCurrentDto>)
            var consents = await _api.GetAsync<List<ConsentCurrentDto>>($"api/consents/student/{studentId}");

            ViewBag.StudentId = studentId;
            return View(consents ?? []);
        }
        catch (HttpRequestException)
        {
            TempData["Error"] = "Could not load forms from the server.";
            return RedirectToAction(nameof(Index), new { studentId });
        }
    }

    // POST: /Forms/Sign
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Sign(SignConsentRequest request)
    {
        try
        {
            // ApiClient.PostAsync returns the Data property (ConsentReceiptDto now)
            var receipt = await _api.PostAsync<SignConsentRequest, ConsentReceiptDto>(
                "api/consents/sign", request);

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

        return RedirectToAction(nameof(Index), new { request.StudentID });
    }
}
