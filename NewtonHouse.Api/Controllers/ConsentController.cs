#nullable disable
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NewtonHouse.Core.Dtos.Common;
using NewtonHouse.Core.Dtos.Consent;
using NewtonHouse.Core.Services;

namespace NewtonHouse.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ConsentController(IConsentService consentService, ILogger<ConsentController> logger) : ControllerBase
{
    private readonly IConsentService _consentService = consentService;
    private readonly ILogger<ConsentController> _logger = logger;

    // ------------------------------------------------------------
    // GET /api/consent/student/{studentId}
    // ------------------------------------------------------------
    [HttpGet("student/{studentId:int}")]
    public async Task<ActionResult<ApiResponse<List<ConsentCurrentDto>>>> GetStudentConsents(int studentId)
    {
        try
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var result = await _consentService.GetStudentConsentsAsync(studentId, userId);
            return Ok(ApiResponse<List<ConsentCurrentDto>>.Ok(result));
        }
        catch (UnauthorizedAccessException ex)
        {
            return StatusCode(403, ApiResponse<List<ConsentCurrentDto>>.Fail(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error fetching consents for student {StudentId}", studentId);
            return StatusCode(500, ApiResponse<List<ConsentCurrentDto>>.Fail("An error occurred. Please try again."));
        }
    }

    // ------------------------------------------------------------
    // GET /api/consent/{consentId}
    // ------------------------------------------------------------
    [HttpGet("{consentId:int}")]
    public async Task<ActionResult<ApiResponse<ConsentDto>>> GetConsent(int consentId)
    {
        try
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var result = await _consentService.GetConsentByIdAsync(consentId, userId);
            return Ok(ApiResponse<ConsentDto>.Ok(result));
        }
        catch (UnauthorizedAccessException ex)
        {
            return StatusCode(403, ApiResponse<ConsentDto>.Fail(ex.Message));
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(ApiResponse<ConsentDto>.Fail(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error fetching consent {ConsentId}", consentId);
            return StatusCode(500, ApiResponse<ConsentDto>.Fail("An error occurred. Please try again."));
        }
    }

    // ------------------------------------------------------------
    // POST /api/consent/sign
    // ------------------------------------------------------------
    [HttpPost("sign")]
    [Authorize(Roles = "Parent")]
    public async Task<ActionResult<ApiResponse<ConsentReceiptDto>>> SignConsent([FromBody] SignConsentRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        try
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "127.0.0.1";

            var receipt = await _consentService.SignConsentAsync(request, userId, ipAddress);

            return Ok(ApiResponse<ConsentReceiptDto>.Ok(receipt, "Form signed successfully."));
        }
        catch (UnauthorizedAccessException ex)
        {
            return StatusCode(403, ApiResponse<ConsentReceiptDto>.Fail(ex.Message));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ApiResponse<ConsentReceiptDto>.Fail(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error signing consent");
            return StatusCode(500, ApiResponse<ConsentReceiptDto>.Fail("An error occurred. Please try again."));
        }
    }

    // ------------------------------------------------------------
    // GET /api/consent/type-by-code/{code}
    // Used by the MVC OperationsController to resolve ConsentTypeID
    // ------------------------------------------------------------
    [HttpGet("type-by-code/{code}")]
    [AllowAnonymous]
    public async Task<ActionResult<ApiResponse<int>>> GetConsentTypeIdByCode(string code)
    {
        try
        {
            var consentTypeId = await _consentService.GetConsentTypeIdByCodeAsync(code);

            if (consentTypeId == 0)
                return NotFound(ApiResponse<int>.NotFound($"No consent type with code '{code}'."));

            return Ok(ApiResponse<int>.Ok(consentTypeId));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error fetching consent type by code {Code}", code);
            return StatusCode(500, ApiResponse<int>.Fail("An error occurred. Please try again."));
        }
    }
}