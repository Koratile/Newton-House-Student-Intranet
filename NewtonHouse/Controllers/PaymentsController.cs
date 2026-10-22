#nullable disable
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NewtonHouse.Core.Clients;
using System.Text.Json;
using System.Net.Http.Headers;

namespace NewtonHouse.Controllers;

[Authorize]
public class PaymentsController(ApiClient _api) : Controller
{
    // ============================================================
    // ADMIN: List all invoices
    // ============================================================
    [Authorize(Roles = "Admin,HeadOfDepartment")]
    public async Task<IActionResult> Index()
    {
        var data = await _api.GetAsync<JsonElement>("api/payments/invoices");
        return View(data);
    }

    // ============================================================
    // ADMIN: Create Invoice (GET form)
    // ============================================================
    [Authorize(Roles = "Admin")]
    [HttpGet]
    public IActionResult CreateInvoice()
    {
        return View();
    }

    // ============================================================
    // ADMIN: Create Invoice (POST)
    // ============================================================
    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> CreateInvoice(int studentId, byte feeTypeId, string description, decimal amount, DateOnly dueDate, string term)
    {
        var payload = new
        {
            studentID = studentId,
            feeTypeID = feeTypeId,
            description,
            amount,
            dueDate,
            term
        };

        try
        {
            await _api.PostAsync<object, object>("api/payments/invoices", payload);
            TempData["Success"] = "Invoice created successfully.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            TempData["Error"] = "Error: " + ex.Message;
            return View();
        }
    }

    // ============================================================
    // ADMIN: Verify a payment
    // ============================================================
    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> Verify(int paymentId)
    {
        try
        {
            await _api.PostAsync<object, object>($"api/payments/{paymentId}/verify", new { });
            TempData["Success"] = "Payment verified and invoice updated.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = "Error: " + ex.Message;
        }
        return RedirectToAction(nameof(Index));
    }

    // ============================================================
    // PARENT: View their child's invoices
    // ============================================================
    [Authorize(Roles = "Parent,Student")]
    public async Task<IActionResult> MyFees(int? studentId)
    {
        // If admin passes a studentId, use it. Otherwise, resolve from logged-in user.
        int id;
        if (User.IsInRole("Admin") || User.IsInRole("Teacher"))
        {
            id = studentId ?? 1; // Default for demo
        }
        else
        {
            var userIdStr = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            int.TryParse(userIdStr, out var userId);

            var resolvedId = await _api.GetAsync<int?>($"api/students/by-parent-user/{userId}");
            if (!resolvedId.HasValue) return Forbid();
            id = resolvedId.Value;
        }

        var data = await _api.GetAsync<JsonElement>($"api/payments/student/{id}/invoices");
        ViewBag.StudentID = id;
        return View(data);
    }

    // ============================================================
    // PARENT: Upload Proof of Payment
    // ============================================================
    [Authorize(Roles = "Parent,Admin")]
    [HttpPost]
    public async Task<IActionResult> Upload(int invoiceId, decimal amount, IFormFile file)
    {
        if (file == null || file.Length == 0)
        {
            TempData["Error"] = "Please select a PDF file.";
            return RedirectToAction(nameof(MyFees));
        }

        try
        {
            using var content = new MultipartFormDataContent();
            content.Add(new StringContent(invoiceId.ToString()), "invoiceId");
            content.Add(new StringContent(amount.ToString()), "amount");

            var fileContent = new StreamContent(file.OpenReadStream());
            fileContent.Headers.ContentType = new MediaTypeHeaderValue("application/pdf");
            content.Add(fileContent, "file", file.FileName);

            var success = await _api.PostMultipartAsync("api/payments/upload", content);

            TempData[success ? "Success" : "Error"] = success
                ? "Payment uploaded. Awaiting admin verification."
                : "Upload failed. Please try again.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = "Error: " + ex.Message;
        }
        return RedirectToAction(nameof(MyFees));
    }
}