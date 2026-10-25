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

    public PaymentService(DBContext db)
    {
        _db = db;
    }

    public async Task<List<InvoiceSummaryDto>> GetStatementsForParentAsync(int parentUserId)
    {
        // TODO: Implement database query
        return new List<InvoiceSummaryDto>();
    }

    public async Task<List<PaymentHistoryDto>> GetPaymentHistoryAsync(int invoiceId, int parentUserId)
    {
        // TODO: Implement database query
        return new List<PaymentHistoryDto>();
    }

    public async Task<InvoiceSummaryDto> InitiatePaymentAsync(InitiatePaymentDto dto, int parentUserId)
    {
        // TODO: Implement payment gateway logic
        throw new NotImplementedException();
    }

    public async Task<List<InvoiceSummaryDto>> GetFeeRemindersAsync(int parentUserId)
    {
        // TODO: Implement database query
        return new List<InvoiceSummaryDto>();
    }

    public async Task<ProofOfPaymentDto> UploadProofAsync(int paymentId, IFormFile file, int parentUserId)
    {
        // TODO: Implement file upload logic
        throw new NotImplementedException();
    }

    public async Task<bool> VerifyPaymentAsync(int paymentId, int adminUserId)
    {
        // TODO: Implement verification logic
        return true;
    }
}