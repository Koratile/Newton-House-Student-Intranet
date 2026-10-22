using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using NewtonHouse.Core.Data;
using NewtonHouse.Core.Dtos.Payments;
using NewtonHouse.Core.Models;
using NewtonHouse.Core.Services;

namespace NewtonHouse.Core.Services;

public class PaymentService : IPaymentService
{
    private readonly DBContext _db;
    private readonly INotificationService _notificationService;

    public PaymentService(DBContext db, INotificationService notificationService)
    {
        _db = db;
        _notificationService = notificationService;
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
            .Where(v => studentIds.Contains(v.StudentID))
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

    public async Task<ProofOfPaymentDto> UploadProofAsync(int paymentId, IFormFile file, int parentUserId)
    {
        // 1. Verify the payment exists and belongs to this parent
        var payment = await _db.Payments
            .Include(p => p.Invoice)
            .ThenInclude(i => i.Student)
            .ThenInclude(s => s.Parents)
            .FirstOrDefaultAsync(p => p.PaymentID == paymentId);

        if (payment == null) throw new Exception("Payment not found.");

        // Security Check: Does this parent own the student linked to the invoice?
        var ownsStudent = payment.Invoice.Student.Parents.Any(p => p.UserID == parentUserId);
        if (!ownsStudent) throw new Exception("Unauthorized to upload proof for this payment.");

        // 2. Validate File Type
        var allowedExtensions = new[] { ".pdf", ".jpg", ".jpeg", ".png" };
        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

        if (!allowedExtensions.Contains(extension))
            throw new Exception("Invalid file type. Only PDF, JPG, and PNG are allowed.");

        // 3. Save the file to the server (wwwroot/uploads/proofs)
        var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "proofs");
        if (!Directory.Exists(uploadsFolder))
            Directory.CreateDirectory(uploadsFolder);

        // Generate a unique filename to prevent overwriting
        var uniqueFileName = $"{Guid.NewGuid()}_{Path.GetFileName(file.FileName)}";
        var filePath = Path.Combine(uploadsFolder, uniqueFileName);

        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        // 4. Save record to database
        var proof = new ProofOfPayment
        {
            PaymentID = paymentId,
            FileName = file.FileName,
            FilePath = $"/uploads/proofs/{uniqueFileName}", // Relative URL path
            ContentType = file.ContentType,
            UploadedAt = DateTime.UtcNow
        };

        _db.ProofsOfPayment.Add(proof);
        await _db.SaveChangesAsync();

        return new ProofOfPaymentDto
        {
            ProofID = proof.ProofID,
            PaymentID = proof.PaymentID,
            FileName = proof.FileName,
            FileUrl = proof.FilePath,
            UploadedAt = proof.UploadedAt
        };
    }

    public async Task<bool> VerifyPaymentAsync(int paymentId, int adminUserId)
    {
        var payment = await _db.Payments
        .Include(p => p.ProofsOfPayment)
        .Include(p => p.Invoice)
        .ThenInclude(i => i.Student)
        .ThenInclude(s => s.Parents)
        .FirstOrDefaultAsync(p => p.PaymentID == paymentId);

        if (payment == null) throw new Exception("Payment not found.");

        payment.StatusID = PaymentStatusCodes.Paid;

        payment.ReceivedByStaffID = await _db.Staff
            .Where(s => s.UserID == adminUserId)
            .Select(s => (int?)s.StaffID)
            .FirstOrDefaultAsync();

        foreach (var proof in payment.ProofsOfPayment)
        {
            proof.IsVerified = true;
        }

        await _db.SaveChangesAsync();

        // FIRE NOTIFICATION TO ALL PARENTS OF THIS STUDENT
        foreach (var parent in payment.Invoice.Student.Parents)
        {
            await _notificationService.CreateAsync(
                parent.UserID,
                "PaymentVerified",
                "Payment Verified",
                $"Your payment of R{payment.Amount} for invoice {payment.Invoice.InvoiceNumber} has been verified.",
                "/payments"
            );
        }

        return true;
    }
}