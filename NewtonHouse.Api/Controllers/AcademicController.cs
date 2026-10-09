#nullable disable
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NewtonHouse.Core.Data;
using NewtonHouse.Core.Dtos.Academic;
using NewtonHouse.Core.Dtos.Common;

namespace NewtonHouse.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AcademicController : ControllerBase
{
    private readonly DBContext _context;

    public AcademicController(DBContext context)
    {
        _context = context;
    }

    [HttpGet("overview")]
    public async Task<ActionResult<ApiResponse<AcademicOverviewDto>>> GetOverview()
    {
        var dto = new AcademicOverviewDto
        {
            OverallAverage = 0,
            SubjectCount = await _context.Subjects.CountAsync(),
            UpcomingAssessmentCount = await _context.Assessments
                .CountAsync(a => a.DueDate >= DateOnly.FromDateTime(DateTime.UtcNow)),
            Trend = new List<AcademicTrendPointDto>
            {
                new() { Term = "Term 1", OverallAverage = 0 },
                new() { Term = "Term 2", OverallAverage = 0 },
                new() { Term = "Term 3", OverallAverage = 0 }
            },
            UpcomingAssessments = new List<AssessmentItemDto>(),
            LatestReportCard = null,
            LatestComment = null,
            LatestSupportUpdate = null
        };

        return Ok(ApiResponse<AcademicOverviewDto>.Ok(dto));
    }
}