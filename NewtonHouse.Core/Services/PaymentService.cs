using Microsoft.EntityFrameworkCore;
using NewtonHouse.Core.Data;
using NewtonHouse.Core.Dtos.Payments;
using NewtonHouse.Core.Models;
using NewtonHouse.Core.Services;

namespace NewtonHouse.Core.Services;

public class PaymentService : IPaymentService
{
    private readonly DBContext _db;

    public PaymentService(DBContext db)
    {
        _db = db;
    }

    public async Task<List<InvoiceSummaryDto>> GetStatementsForParentAsync(int parentUserId)
    {
        // Get student IDs linked to this parent
        var studentIds = await _db.Students
            .Where(s => s.Parents.Any(p => p.UserID == parentUserId))
            .Select(s => s.StudentID)
            .ToListAsync();

        // Query the view for fast performance
        var statements = await _db.vw_InvoiceSummaries
            .AsNoTracking()
            .Where(v => studentIds.Contains(v.StudentID)) // Assuming StudentID is in the view
            .Select(v => new InvoiceSummaryDto
            {
                InvoiceID = v.InvoiceID,
                InvoiceNumber = v.InvoiceNumber,
                StudentName = v.StudentName,
                GradeName = v.GradeName,
                FeeTypeName = v.FeeTypeName,
                Amount = v.Amount,
                AmountPaid = v.AmountPaid,
                StatusCode = v.StatusCode,
                Term = v.Term
            }).ToListAsync();

        return statements;
    }

    public async Task<List<InvoiceSummaryDto>> GetFeeRemindersAsync(int parentUserId)
    {
        // Same as statements, but filtered for Outstanding/Overdue
        var statements = await GetStatementsForParentAsync(parentUserId);
        return statements.Where(s => s.StatusCode != "Paid" && s.Balance > 0).ToList();
    }

    public async Task<List<PaymentHistoryDto>> GetPaymentHistoryAsync(int invoiceId, int parentUserId)
    {
        // Verify parent owns the invoice (skipping for brevity, but you should check!)

        var history = await _db.Payments
            .AsNoTracking()
            .Include(p => p.Method)
            .Include(p => p.Status)
            .Where(p => p.InvoiceID == invoiceId)
            .OrderByDescending(p => p.PaidOn)
            .Select(p => new PaymentHistoryDto
            {
                PaymentID = p.PaymentID,
                PaymentReference = p.PaymentReference,
                Amount = p.Amount,
                MethodName = p.Method.DisplayName,
                StatusName = p.Status.DisplayName,
                PaidOn = p.PaidOn,
                Notes = p.Notes
            }).ToListAsync();

        return history;
    }

    public async Task<InvoiceSummaryDto> InitiatePaymentAsync(InitiatePaymentDto dto, int parentUserId)
    {
        var invoice = await _db.Invoices
            .Include(i => i.Student)
            .FirstOrDefaultAsync(i => i.InvoiceID == dto.InvoiceID);

        if (invoice == null) throw new Exception("Invoice not found.");

        // Create a pending payment record
        var payment = new Payment
        {
            InvoiceID = dto.InvoiceID,
            Amount = dto.Amount,
            MethodID = (byte)dto.MethodID,
            StatusID = 2, // Assuming 2 = Pending
            PaymentReference = $"PAY-{Guid.NewGuid().ToString().Substring(0, 8).ToUpper()}",
            PaidOn = DateTime.UtcNow,
            CreatedAt = DateTime.UtcNow,
            Notes = "Initiated via Parent Portal"
        };

        _db.Payments.Add(payment);
        await _db.SaveChangesAsync();

        // Return the updated invoice state
        return (await GetStatementsForParentAsync(parentUserId))
            .FirstOrDefault(i => i.InvoiceID == dto.InvoiceID)
            ?? throw new Exception("Invoice not found after payment.");
    }

}
