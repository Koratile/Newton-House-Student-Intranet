#nullable disable
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NewtonHouse.Core.Data;
using NewtonHouse.Core.Dtos.Common;
using NewtonHouse.Core.Models;

namespace NewtonHouse.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PaymentsController : ControllerBase
{
    private readonly DBContext _context;
    private readonly IWebHostEnvironment _env;

    public PaymentsController(DBContext context, IWebHostEnvironment env)
    {
        _context = context;
        _env = env;
    }

    // ------------------------------------------------------------
    // GET /api/payments/invoices
    // List all invoices (Admin view)
    // ------------------------------------------------------------
    [HttpGet("invoices")]
    [Authorize(Roles = "Admin,HeadOfDepartment")]
    public async Task<ActionResult<ApiResponse<object>>> GetAllInvoices()
    {
        var invoices = await _context.vw_InvoiceSummaries
            .AsNoTracking()
            .OrderByDescending(i => i.IssueDate)
            .Select(i => new
            {
                i.InvoiceID,
                i.InvoiceNumber,
                i.StudentName,
                i.FeeTypeName,
                i.Amount,
                i.AmountPaid,
                i.Balance,
                i.StatusName,
                i.DueDate
            })
            .ToListAsync();

        return Ok(ApiResponse<object>.Ok(invoices));
    }

    // ------------------------------------------------------------
    // GET /api/payments/student/{studentId}/invoices
    // List invoices for a specific student (Parent/Student view)
    // ------------------------------------------------------------
    [HttpGet("student/{studentId:int}/invoices")]
    public async Task<ActionResult<ApiResponse<object>>> GetStudentInvoices(int studentId)
    {
        var invoices = await _context.vw_InvoiceSummaries
            .AsNoTracking()
            .Where(i => i.StudentID == studentId)
            .OrderByDescending(i => i.IssueDate)
            .Select(i => new
            {
                i.InvoiceID,
                i.InvoiceNumber,
                i.FeeTypeName,
                i.Amount,
                i.AmountPaid,
                i.Balance,
                i.StatusName,
                i.DueDate
            })
            .ToListAsync();

        return Ok(ApiResponse<object>.Ok(invoices));
    }

    // ------------------------------------------------------------
    // POST /api/payments/invoices
    // Admin creates a new invoice
    // ------------------------------------------------------------
    [HttpPost("invoices")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse<object>>> CreateInvoice([FromBody] CreateInvoiceDto dto)
    {
        if (!await _context.Students.AnyAsync(s => s.StudentID == dto.StudentID))
            return BadRequest(ApiResponse<object>.Fail("Student not found."));

        if (!await _context.FeeTypes.AnyAsync(f => f.FeeTypeID == dto.FeeTypeID))
            return BadRequest(ApiResponse<object>.Fail("Fee type not found."));

        // Generate invoice number (e.g., INV-2026-0001)
        var count = await _context.Invoices.CountAsync();
        var invoiceNumber = $"INV-{DateTime.UtcNow.Year}-{count + 1:D4}";

        var invoice = new Invoice
        {
            InvoiceNumber = invoiceNumber,
            StudentID = dto.StudentID,
            FeeTypeID = dto.FeeTypeID,
            Description = dto.Description,
            Amount = dto.Amount,
            AmountPaid = 0,
            IssueDate = DateOnly.FromDateTime(DateTime.UtcNow),
            DueDate = dto.DueDate,
            AcademicYear = (short)DateTime.UtcNow.Year,
            Term = dto.Term,
            StatusID = 1, // Pending
            CreatedAt = DateTime.UtcNow
        };

        _context.Invoices.Add(invoice);
        await _context.SaveChangesAsync();

        return Ok(ApiResponse<object>.Ok(new { invoice.InvoiceID, invoice.InvoiceNumber }, "Invoice created."));
    }

    // ------------------------------------------------------------
    // POST /api/payments/upload
    // Parent uploads proof of payment for an invoice
    // ------------------------------------------------------------
    [HttpPost("upload")]
    [Authorize(Roles = "Admin,Parent")]
    public async Task<ActionResult<ApiResponse<object>>> UploadProofOfPayment(
        [FromForm] int invoiceId,
        [FromForm] decimal amount,
        [FromForm] IFormFile file)
    {
        // 1. Validate Invoice
        var invoice = await _context.Invoices.FindAsync(invoiceId);
        if (invoice == null)
            return NotFound(ApiResponse<object>.NotFound("Invoice not found."));

        // 2. Validate File (Max 5MB, PDF only)
        if (file == null || file.Length == 0)
            return BadRequest(ApiResponse<object>.Fail("Please upload a file."));

        if (file.Length > 5 * 1024 * 1024)
            return BadRequest(ApiResponse<object>.Fail("File is too large. Max 5MB."));

        if (Path.GetExtension(file.FileName).ToLower() != ".pdf")
            return BadRequest(ApiResponse<object>.Fail("Only PDF files are allowed."));

        // 3. Save File to wwwroot/uploads
        var uploadsFolder = Path.Combine(_env.WebRootPath, "uploads");
        if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);

        var uniqueFileName = Guid.NewGuid().ToString() + ".pdf";
        var filePath = Path.Combine(uploadsFolder, uniqueFileName);

        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        // 4. Record Payment (Status = Pending Verification)
        var paymentCount = await _context.Payments.CountAsync();
        var reference = $"PAY-{DateTime.UtcNow.Year}-{paymentCount + 1:D4}";

        var payment = new Payment
        {
            InvoiceID = invoiceId,
            Amount = amount,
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
            FileName = file.FileName,
            FilePath = "/uploads/" + uniqueFileName,
            ContentType = "application/pdf",
            UploadedAt = DateTime.UtcNow,
            IsVerified = false
        };
        _context.ProofOfPayments.Add(proof);
        await _context.SaveChangesAsync();

        return Ok(ApiResponse<object>.Ok(null, "Payment proof uploaded. Awaiting admin verification."));
    }

    // ------------------------------------------------------------
    // POST /api/payments/{paymentId}/verify
    // Admin verifies the uploaded PDF and approves the payment
    // ------------------------------------------------------------
    [HttpPost("{paymentId:int}/verify")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse<object>>> VerifyPayment(int paymentId)
    {
        var payment = await _context.Payments.FindAsync(paymentId);
        if (payment == null) return NotFound(ApiResponse<object>.NotFound("Payment not found."));

        // 1. Mark payment as Paid (Status 2 = Paid)
        payment.StatusID = 2;

        // 2. Mark the proof as verified
        var proof = await _context.ProofOfPayments.FirstOrDefaultAsync(p => p.PaymentID == paymentId);
        if (proof != null) proof.IsVerified = true;

        // 3. The Database Trigger (trg_Payment_UpdateInvoice) 
        // automatically updates the Invoice balance when we save this.
        await _context.SaveChangesAsync();

        return Ok(ApiResponse<object>.Ok(null, "Payment verified and invoice updated."));
    }
}

// DTO for creating invoices
public class CreateInvoiceDto
{
    public int StudentID { get; set; }
    public byte FeeTypeID { get; set; }
    public string Description { get; set; }
    public decimal Amount { get; set; }
    public DateOnly DueDate { get; set; }
    public string Term { get; set; }
}