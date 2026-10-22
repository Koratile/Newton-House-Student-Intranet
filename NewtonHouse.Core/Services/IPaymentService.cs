using Microsoft.AspNetCore.Http;
using NewtonHouse.Core.Dtos.Payments;

namespace NewtonHouse.Core.Services;

public interface IPaymentService
{
    Task<List<InvoiceSummaryDto>> GetStatementsForParentAsync(int parentUserId);
    Task<List<PaymentHistoryDto>> GetPaymentHistoryAsync(int invoiceId, int parentUserId);
    Task<InvoiceSummaryDto> InitiatePaymentAsync(InitiatePaymentDto dto, int parentUserId);
    Task<List<InvoiceSummaryDto>> GetFeeRemindersAsync(int parentUserId);
    Task<ProofOfPaymentDto> UploadProofAsync(int paymentId, IFormFile file, int parentUserId);
    Task<bool> VerifyPaymentAsync(int paymentId, int adminUserId);
}
