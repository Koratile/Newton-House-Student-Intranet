#nullable disable
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NewtonHouse.Core.Clients;
using System.Net.Http.Headers;

namespace NewtonHouse.Controllers;

[Authorize(Roles = "Admin,Parent")]
public class PaymentsController(ApiClient _api, IHttpClientFactory factory) : Controller
{
    [HttpGet]
    public IActionResult Upload(int? invoiceId)
    {
        ViewBag.InvoiceId = invoiceId ?? 1;
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Upload(int invoiceId, decimal amount, IFormFile file)
    {
        if (file == null || file.Length == 0) return BadRequest("File missing.");

        // We need to manually build the multipart form data
        using var content = new MultipartFormDataContent();
        content.Add(new StringContent(invoiceId.ToString()), "invoiceId");
        content.Add(new StringContent(amount.ToString()), "amount");

        var fileContent = new StreamContent(file.OpenReadStream());
        fileContent.Headers.ContentType = new MediaTypeHeaderValue("application/pdf");
        content.Add(fileContent, "file", file.FileName);

        // Use the ApiClient's underlying HttpClient to post the form
        var response = await _api.PostMultipartAsync("api/payments/upload", content);

        if (response)
            TempData["Success"] = "Payment uploaded successfully!";
        else
            TempData["Error"] = "Failed to upload payment.";

        return RedirectToAction("Upload");
    }
}