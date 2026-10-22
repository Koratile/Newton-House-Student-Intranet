using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NewtonHouse.Core.Dtos.Common;
using NewtonHouse.Core.Dtos.Payments;
using NewtonHouse.Core.Services;

namespace NewtonHouse.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize] // base: require authentication; roles are per-action
public class PaymentsController : ControllerBase
{
    private readonly IPaymentService _paymentService;

    public PaymentsController(IPaymentService paymentService)
    {
        _paymentService = paymentService;
    }

    private int GetUserId() =>
        int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);

    // ---------------- Parent endpoints ----------------

    [HttpGet("statements")]
    [Authorize(Roles = "Parent")]
    public async Task<ActionResult<ApiResponse<List<InvoiceSummaryDto>>>> GetStatements()
    {
        var data = await _paymentService.GetStatementsForParentAsync(GetUserId());
        return Ok(ApiResponse<List<InvoiceSummaryDto>>.Ok(data));
    }

    [HttpGet("reminders")]
    [Authorize(Roles = "Parent")]
    public async Task<ActionResult<ApiResponse<List<InvoiceSummaryDto>>>> GetReminders()
    {
        var data = await _paymentService.GetFeeRemindersAsync(GetUserId());
        return Ok(ApiResponse<List<InvoiceSummaryDto>>.Ok(data));
    }

    [HttpGet("history/{invoiceId:int}")]
    [Authorize(Roles = "Parent")]
    public async Task<ActionResult<ApiResponse<List<PaymentHistoryDto>>>> GetHistory(int invoiceId)
    {
        var data = await _paymentService.GetPaymentHistoryAsync(invoiceId, GetUserId());
        return Ok(ApiResponse<List<PaymentHistoryDto>>.Ok(data));
    }

    [HttpPost("initiate")]
    [Authorize(Roles = "Parent")]
    public async Task<ActionResult<ApiResponse<InvoiceSummaryDto>>> InitiatePayment(
        [FromBody] InitiatePaymentDto dto)
    {
        try
        {
            var result = await _paymentService.InitiatePaymentAsync(dto, GetUserId());
            return Ok(ApiResponse<InvoiceSummaryDto>.Ok(result));
        }
        catch (Exception ex)
        {
            return BadRequest(ApiResponse<InvoiceSummaryDto>.Fail(ex.Message));
        }
    }

    // POST: api/payments/{paymentId}/upload-proof
    [HttpPost("{paymentId:int}/upload-proof")]
    [Authorize(Roles = "Parent")]
    [RequestSizeLimit(5_000_000)] // 5 MB
    [Consumes("multipart/form-data")]
    public async Task<ActionResult<ApiResponse<ProofOfPaymentDto>>> UploadProof(
        int paymentId,
        [FromForm] IFormFile file)
    {
        if (file == null || file.Length == 0)
            return BadRequest(ApiResponse<ProofOfPaymentDto>.Fail("No file uploaded."));

        try
        {
            var result = await _paymentService.UploadProofAsync(paymentId, file, GetUserId());
            return Ok(ApiResponse<ProofOfPaymentDto>.Ok(result));
        }
        catch (Exception ex)
        {
            return BadRequest(ApiResponse<ProofOfPaymentDto>.Fail(ex.Message));
        }
    }

    // ---------------- Admin endpoints ----------------

    // PUT: api/payments/{paymentId}/verify
    [HttpPut("{paymentId:int}/verify")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse<bool>>> VerifyPayment(int paymentId)
    {
        try
        {
            var result = await _paymentService.VerifyPaymentAsync(paymentId, GetUserId());
            return Ok(ApiResponse<bool>.Ok(result));
        }
        catch (Exception ex)
        {
            return BadRequest(ApiResponse<bool>.Fail(ex.Message));
        }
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