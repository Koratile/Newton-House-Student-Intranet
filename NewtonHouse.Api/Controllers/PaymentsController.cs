using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NewtonHouse.Core.Dtos.Common;
using NewtonHouse.Core.Dtos.Payments;
using NewtonHouse.Core.Services;

namespace NewtonHouse.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Parent")]
public class PaymentsController : ControllerBase
{
    private readonly IPaymentService _paymentService;

    public PaymentsController(IPaymentService paymentService)
    {
        _paymentService = paymentService;
    }

    private int GetUserId() => int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);

    [HttpGet("statements")]
    public async Task<ActionResult<ApiResponse<List<InvoiceSummaryDto>>>> GetStatements()
    {
        var data = await _paymentService.GetStatementsForParentAsync(GetUserId());
        return Ok(ApiResponse<List<InvoiceSummaryDto>>.Ok(data));
    }

    [HttpGet("reminders")]
    public async Task<ActionResult<ApiResponse<List<InvoiceSummaryDto>>>> GetReminders()
    {
        var data = await _paymentService.GetFeeRemindersAsync(GetUserId());
        return Ok(ApiResponse<List<InvoiceSummaryDto>>.Ok(data));
    }

    [HttpGet("history/{invoiceId:int}")]
    public async Task<ActionResult<ApiResponse<List<PaymentHistoryDto>>>> GetHistory(int invoiceId)
    {
        var data = await _paymentService.GetPaymentHistoryAsync(invoiceId, GetUserId());
        return Ok(ApiResponse<List<PaymentHistoryDto>>.Ok(data));
    }

    [HttpPost("initiate")]
    public async Task<ActionResult<ApiResponse<InvoiceSummaryDto>>> InitiatePayment([FromBody] InitiatePaymentDto dto)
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
}