#nullable disable
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NewtonHouse.Core.Clients;
using NewtonHouse.Core.Dtos.Payments;
using System.Net.Http.Headers;

namespace NewtonHouse.Controllers;

[Authorize]
public class PaymentsController(ApiClient _api) : Controller
{
    private async Task<int?> ResolveStudentId(int? requested)
    {
        if (User.IsInRole("Admin") || User.IsInRole("Teacher")) return requested;

        var userIdStr = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (!int.TryParse(userIdStr, out var userId)) return null;

        try
        {
            if (User.IsInRole("Student")) return await _api.GetAsync<int?>($"api/people/students/by-user/{userId}");
            if (User.IsInRole("Parent")) return requested ?? await _api.GetAsync<int?>($"api/people/students/by-parent-user/{userId}");
        }
        catch (HttpRequestException) { return null; }

        return null;
    }

    [Authorize(Roles = "Admin,HeadOfDepartment")]
    public async Task<IActionResult> Index()
    {
        try
        {
            var data = await _api.GetAsync<List<InvoiceSummaryDto>>("api/payments/invoices");
            return View(data ?? []);
        }
        catch (HttpRequestException)
        {
            TempData["Error"] = "Could not load invoices.";
            return View(new List<InvoiceSummaryDto>());
        }
    }

    [Authorize(Roles = "Parent,Student,Admin")]
    public async Task<IActionResult> MyFees(int? studentId)
    {
        var id = await ResolveStudentId(studentId);
        if (id is null)
        {
            TempData["Error"] = "No student linked or selected.";
            return RedirectToAction("Index", "Dashboard");
        }

        try
        {
            var data = await _api.GetAsync<List<InvoiceSummaryDto>>($"api/payments/student/{id}/invoices");
            ViewBag.StudentID = id;
            return View(data ?? []);
        }
        catch (HttpRequestException)
        {
            TempData["Error"] = "Could not load fee information.";
            ViewBag.StudentID = id;
            return View(new List<InvoiceSummaryDto>());
        }
    }

    [Authorize(Roles = "Parent,Admin")]
    [HttpPost]
    public async Task<IActionResult> Upload(int invoiceId, decimal amount, IFormFile file, int? studentId)
    {
        if (file == null || file.Length == 0)
        {
            TempData["Error"] = "Please select a PDF.";
            return RedirectToAction(nameof(MyFees), new { studentId });
        }

        using var content = new MultipartFormDataContent();
        content.Add(new StringContent(invoiceId.ToString()), "invoiceId");
        content.Add(new StringContent(amount.ToString()), "amount");
        var fileContent = new StreamContent(file.OpenReadStream());
        fileContent.Headers.ContentType = new MediaTypeHeaderValue("application/pdf");
        content.Add(fileContent, "file", file.FileName);

        var success = await _api.PostMultipartAsync("api/payments/upload", content);
        TempData[success ? "Success" : "Error"] = success ? "Uploaded successfully. Awaiting admin verification." : "Upload failed.";
        return RedirectToAction(nameof(MyFees), new { studentId });
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public IActionResult CreateInvoice() => View();

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> CreateInvoice(CreateInvoiceDto dto)
    {
        if (!ModelState.IsValid) return View(dto);

        try
        {
            await _api.PostAsync<CreateInvoiceDto, object>("api/payments/invoices", dto);
            TempData["Success"] = "Invoice created.";
            return RedirectToAction(nameof(Index));
        }
        catch (HttpRequestException)
        {
            ModelState.AddModelError("", "Could not create invoice.");
            return View(dto);
        }
    }

    [Authorize(Roles = "Admin,HeadOfDepartment")]
    public async Task<IActionResult> VerifyProofs(int invoiceId)
    {
        try
        {
            var data = await _api.GetAsync<List<PaymentHistoryDto>>($"api/payments/history/{invoiceId}");
            ViewBag.InvoiceID = invoiceId;
            return View(data ?? []);
        }
        catch (HttpRequestException)
        {
            TempData["Error"] = "Could not load payment history.";
            ViewBag.InvoiceID = invoiceId;
            return View(new List<PaymentHistoryDto>());
        }
    }

    [Authorize(Roles = "Admin,HeadOfDepartment")]
    [HttpPost]
    public async Task<IActionResult> VerifyPayment(int paymentId, int invoiceId)
    {
        try
        {
            await _api.PutAsync<object>($"api/payments/{paymentId}/verify", new { });
            TempData["Success"] = "Payment verified and balance updated.";
        }
        catch
        {
            TempData["Error"] = "Could not verify payment.";
        }
        return RedirectToAction(nameof(VerifyProofs), new { invoiceId });
    }
}