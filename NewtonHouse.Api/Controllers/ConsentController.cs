#nullable disable
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NewtonHouse.Core.Dtos.Common;
using NewtonHouse.Core.Dtos.Consent;
using NewtonHouse.Core.Services;
using System.Security.Claims;

namespace NewtonHouse.Api.Controllers;

[ApiController]
[Route("api/[controller]")]   // ✅ fixed typo
[Authorize]
public class ConsentController : ControllerBase
{
    private readonly IConsentService _consentService;

    public ConsentController(IConsentService consentService)
    {
        _consentService = consentService;
    }

    [HttpGet("student/{studentId:int}")]
    public async Task<ActionResult<ApiResponse<List<ConsentCurrentDto>>>> GetStudentConsents(int studentId)
    {
        var result = await _consentService.GetStudentConsentsAsync(studentId);
        return Ok(ApiResponse<List<ConsentCurrentDto>>.Ok(result));
    }

    [HttpPost("sign")]
    [Authorize(Roles = "Parent")]
    public async Task<ActionResult<ApiResponse<ConsentReceiptDto>>> SignConsent([FromBody] SignConsentRequest request)
    {
        try
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            // Capture IP address for POPIA compliance
            var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "127.0.0.1";

            var receipt = await _consentService.SignConsentAsync(request, userId, ipAddress);

            return Ok(ApiResponse<ConsentReceiptDto>.Ok(receipt, "Form signed successfully."));
        }
        catch (Exception ex)
        {
            return BadRequest(ApiResponse<ConsentReceiptDto>.Fail(ex.Message));
        }
    }
}