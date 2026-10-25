#nullable disable
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NewtonHouse.Api.Services;
using NewtonHouse.Core.Dtos.Common;
using NewtonHouse.Core.Dtos.Consent;
using NewtonHouse.Core.Services;
using System.Security.Claims;

namespace NewtonHouse.Api.Controllers;

[ApiController]
[Route("api/[controller])")]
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
    public async Task<ActionResult<ApiResponse<bool>>> SignConsent([FromBody] SignConsentRequest request)
    {
        try
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            // Capture IP Address for POPIA compliance
            var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "127.0.0.1";

            await _consentService.SignConsentAsync(request, userId, ipAddress);

            return Ok(ApiResponse<bool>.Ok(true, "Form signed successfully."));
        }
        catch (Exception ex)
        {
            return BadRequest(ApiResponse<bool>.Fail(ex.Message));
        }
    }
}
