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
public class InvoicesController : ControllerBase
{
    private readonly DBContext _context;
    public InvoicesController(DBContext context) => _context = context;

    [HttpGet]
    [Authorize(Roles = "Admin,HeadOfDepartment")]
    public async Task<ActionResult<ApiResponse<IEnumerable<InvoiceSummaryDto>>>> GetAll()
    {
        var list = await _context.vw_InvoiceSummaries
            .AsNoTracking()
            .OrderByDescending(i => i.IssueDate)
            .Select(i => new InvoiceSummaryDto
            {
                InvoiceID = i.InvoiceID,
                InvoiceNumber = i.InvoiceNumber,
                StudentID = i.StudentID,
                StudentName = i.StudentName,
                GradeName = i.GradeName,
                FeeTypeName = i.FeeTypeName,
                Amount = i.Amount,
                AmountPaid = i.AmountPaid,
                Balance = (decimal)i.Balance,
                IssueDate = i.IssueDate,
                DueDate = i.DueDate,
                StatusCode = i.StatusCode,
                StatusName = i.StatusName,
                IsOverdue = (bool)i.IsOverdue
            })
            .ToListAsync();

        return Ok(ApiResponse<IEnumerable<InvoiceSummaryDto>>.Ok(list));
    }

    [HttpGet("student/{studentId:int}")]
    public async Task<ActionResult<ApiResponse<IEnumerable<InvoiceSummaryDto>>>> GetByStudent(int studentId)
    {
        var list = await _context.vw_InvoiceSummaries
            .AsNoTracking()
            .Where(i => i.StudentID == studentId)
            .OrderByDescending(i => i.IssueDate)
            .Select(i => new InvoiceSummaryDto
            {
                InvoiceID = i.InvoiceID,
                InvoiceNumber = i.InvoiceNumber,
                StudentID = i.StudentID,
                StudentName = i.StudentName,
                GradeName = i.GradeName,
                FeeTypeName = i.FeeTypeName,
                Amount = i.Amount,
                AmountPaid = i.AmountPaid,
                Balance = (decimal)i.Balance,
                IssueDate = i.IssueDate,
                DueDate = i.DueDate,
                StatusCode = i.StatusCode,
                StatusName = i.StatusName,
                IsOverdue = (bool)i.IsOverdue
            })
            .ToListAsync();

        return Ok(ApiResponse<IEnumerable<InvoiceSummaryDto>>.Ok(list));
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse<object>>> Create([FromBody] CreateInvoiceDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        if (!await _context.Students.AnyAsync(s => s.StudentID == dto.StudentID))
            return BadRequest(ApiResponse<object>.Fail($"Student {dto.StudentID} not found."));

        if (!await _context.FeeTypes.AnyAsync(f => f.FeeTypeID == dto.FeeTypeID))
            return BadRequest(ApiResponse<object>.Fail($"Fee type {dto.FeeTypeID} not found."));

        // Generate a unique invoice number
        var seq = await _context.Invoices.CountAsync() + 1;
        var invoiceNumber = $"INV-{dto.AcademicYear}-{seq:D4}";

        var invoice = new Invoice
        {
            InvoiceNumber = invoiceNumber,
            StudentID = dto.StudentID,
            FeeTypeID = dto.FeeTypeID,
            Description = dto.Description,
            Amount = dto.Amount,
            AmountPaid = 0,
            IssueDate = dto.IssueDate,
            DueDate = dto.DueDate,
            AcademicYear = dto.AcademicYear,
            Term = dto.Term,
            StatusID = PaymentStatusCodes.Pending,
            Notes = dto.Notes,
            CreatedAt = DateTime.UtcNow
        };

        _context.Invoices.Add(invoice);
        await _context.SaveChangesAsync();

        return Ok(ApiResponse<object>.Ok(new { invoice.InvoiceID, invoice.InvoiceNumber }, "Invoice created."));
    }

    [HttpPost("{id:int}/payments")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse<object>>> RecordPayment(int id, [FromBody] CreatePaymentDto dto)
    {
        var invoice = await _context.Invoices.FirstOrDefaultAsync(i => i.InvoiceID == id);
        if (invoice is null)
            return NotFound(ApiResponse<object>.NotFound($"Invoice {id} not found."));

        if (dto.Amount <= 0)
            return BadRequest(ApiResponse<object>.Fail("Payment amount must be positive."));

        if (invoice.AmountPaid + dto.Amount > invoice.Amount)
            return BadRequest(ApiResponse<object>.Fail("Payment exceeds remaining balance."));

        // Generate unique payment reference
        var seq = await _context.Payments.CountAsync() + 1;
        var reference = $"PAY-{DateTime.UtcNow.Year}-{seq:D4}";

        _context.Payments.Add(new Payment
        {
            PaymentReference = reference,
            InvoiceID = id,
            Amount = dto.Amount,
            PaidOn = dto.PaidOn ?? DateTime.UtcNow,
            MethodID = dto.MethodID,
            StatusID = PaymentStatusCodes.Paid,
            ExternalReference = dto.ExternalReference,
            ReceivedByStaffID = await GetCurrentStaffIdAsync(),
            Notes = dto.Notes,
            CreatedAt = DateTime.UtcNow
        });

        // Trigger updates Invoice.AmountPaid + StatusID automatically
        await _context.SaveChangesAsync();

        return Ok(ApiResponse<object>.Ok(new { reference }, "Payment recorded."));
    }

    private async Task<int?> GetCurrentStaffIdAsync()
    {
        var userIdStr = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (!int.TryParse(userIdStr, out var userId)) return null;

        return await _context.Staff
            .Where(s => s.UserID == userId)
            .Select(s => (int?)s.StaffID)
            .FirstOrDefaultAsync();
    }
}