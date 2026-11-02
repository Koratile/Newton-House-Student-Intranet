#nullable disable
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NewtonHouse.Core.Data;
using NewtonHouse.Core.Dtos.Common;
using NewtonHouse.Core.Dtos.Payments;
using NewtonHouse.Core.Models;

namespace NewtonHouse.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PaymentsController(DBContext context, IWebHostEnvironment env) : ControllerBase
{
    private readonly DBContext _context = context;
    private readonly IWebHostEnvironment _env = env;

    [HttpGet("invoices")]
    [Authorize(Roles = "Admin,HeadOfDepartment")]
    public async Task<ActionResult<ApiResponse<object>>> GetAllInvoices()
    {
        var invoices = await _context.vw_InvoiceSummaries.AsNoTracking().OrderByDescending(i => i.IssueDate)
            .Select(i => new { i.InvoiceID, i.InvoiceNumber, i.StudentName, i.FeeTypeName, i.Amount, i.AmountPaid, i.Balance, i.StatusName, i.DueDate }).ToListAsync();
        return Ok(ApiResponse<object>.Ok(invoices));
    }

    [HttpGet("student/{studentId:int}/invoices")]
    public async Task<ActionResult<ApiResponse<object>>> GetStudentInvoices(int studentId)
    {
        var invoices = await _context.vw_InvoiceSummaries.AsNoTracking().Where(i => i.StudentID == studentId).OrderByDescending(i => i.IssueDate)
            .Select(i => new { i.InvoiceID, i.InvoiceNumber, i.FeeTypeName, i.Amount, i.AmountPaid, i.Balance, i.StatusName, i.DueDate }).ToListAsync();
        return Ok(ApiResponse<object>.Ok(invoices));
    }

    [HttpPost("invoices")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse<object>>> CreateInvoice([FromBody] CreateInvoiceDto dto)
    {
        if (!await _context.Students.AnyAsync(s => s.StudentID == dto.StudentID))
            return BadRequest(ApiResponse<object>.Fail("Student not found."));

        // ✅ FIXED: Invoice entity only persists StudentID, IssueDate, DueDate, Amount, AmountPaid, StatusID, Description
        var invoice = new Invoice
        {
            StudentID = dto.StudentID,
            IssueDate = dto.IssueDate == default ? DateOnly.FromDateTime(DateTime.UtcNow) : dto.IssueDate,
            DueDate = dto.DueDate,
            Amount = dto.Amount,
            AmountPaid = 0m,
            StatusID = 1,   // Pending / Unpaid — adjust per your status codes
            Description = dto.Description
        };

        _context.Invoices.Add(invoice);
        await _context.SaveChangesAsync();

        return Ok(ApiResponse<object>.Ok(new { invoice.InvoiceID }, "Invoice created."));
    }

    [HttpPost("upload")]
    [Authorize(Roles = "Admin,Parent")]
    public async Task<ActionResult<ApiResponse<object>>> UploadProofOfPayment([FromForm] ProofOfPaymentDto dto)
    {
        // 1. Validate Invoice
        var invoice = await _context.Invoices.FindAsync(dto.InvoiceID);
        if (invoice == null)
            return NotFound(ApiResponse<object>.NotFound("Invoice not found."));

        // 2. Validate File (Max 5MB, PDF only)
        if (dto.File == null || dto.File.Length == 0)
            return BadRequest(ApiResponse<object>.Fail("Please upload a file."));

        if (dto.File.Length > 5 * 1024 * 1024)
            return BadRequest(ApiResponse<object>.Fail("File is too large. Max 5MB."));

        if (Path.GetExtension(dto.File.FileName).ToLower() != ".pdf")
            return BadRequest(ApiResponse<object>.Fail("Only PDF files are allowed."));

        // 3. Save File to wwwroot/uploads
        var uploadsFolder = Path.Combine(_env.WebRootPath, "uploads");
        if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);

        var uniqueFileName = Guid.NewGuid().ToString() + ".pdf";
        var filePath = Path.Combine(uploadsFolder, uniqueFileName);

        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await dto.File.CopyToAsync(stream);
        }

        // 4. Record Payment (Status = Pending Verification)
        var paymentCount = await _context.Payments.CountAsync();
        var reference = $"PAY-{DateTime.UtcNow.Year}-{paymentCount + 1:D4}";

        var payment = new Payment
        {
            InvoiceID = dto.InvoiceID,
            Amount = dto.Amount,
            PaidOn = DateTime.UtcNow,
            MethodID = 1, // EFT
            StatusID = 1, // Pending Verification
            PaymentReference = reference,
            CreatedAt = DateTime.UtcNow
        };
        _context.Payments.Add(payment);
        await _context.SaveChangesAsync(); // Save to get PaymentID

        // 5. Save ProofOfPayment record
        var proof = new ProofOfPayment
        {
            PaymentID = payment.PaymentID,
            FileName = dto.File.FileName,
            FilePath = "/uploads/" + uniqueFileName,
            ContentType = "application/pdf",
            UploadedAt = DateTime.UtcNow,
            IsVerified = false
        };
        _context.ProofOfPayments.Add(proof);
        await _context.SaveChangesAsync();

        return Ok(ApiResponse<object>.Ok(null, "Payment proof uploaded. Awaiting admin verification."));
    }

    [HttpPost("{paymentId:int}/verify")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse<object>>> VerifyPayment(int paymentId)
    {
        var payment = await _context.Payments.FindAsync(paymentId);
        if (payment == null) return NotFound(ApiResponse<object>.NotFound("Payment not found."));
        payment.StatusID = 2;
        var proof = await _context.ProofOfPayments.FirstOrDefaultAsync(p => p.PaymentID == paymentId);
        if (proof != null) proof.IsVerified = true;
        await _context.SaveChangesAsync();
        return Ok(ApiResponse<object>.Ok(null, "Payment verified."));
    }

    [HttpGet("history/{invoiceId:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse<List<PaymentHistoryDto>>>> GetPaymentHistory(int invoiceId)
    {
        var payments = await _context.Payments
            .Include(p => p.Status)
            .Include(p => p.Method)
            .Include(p => p.ProofOfPayments)
            .Where(p => p.InvoiceID == invoiceId)
            .Select(p => new PaymentHistoryDto
            {
                PaymentID = p.PaymentID,
                PaymentReference = p.PaymentReference,
                PaidOn = p.PaidOn,
                Amount = p.Amount,
                MethodName = p.Method.DisplayName,
                StatusCode = p.Status.Code,
                StatusName = p.Status.DisplayName,
                ProofFilePath = p.ProofOfPayments.Select(proof => proof.FilePath).FirstOrDefault()
            })
            .ToListAsync();

        return Ok(ApiResponse<List<PaymentHistoryDto>>.Ok(payments));
    }
}

