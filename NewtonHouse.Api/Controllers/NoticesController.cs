#nullable disable
using System.Security.Claims;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NewtonHouse.Core.Data;
using NewtonHouse.Core.Dtos.Common;
using NewtonHouse.Core.Dtos.Notice;
using NewtonHouse.Core.Models;

namespace NewtonHouse.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class NoticesController : ControllerBase
{
    private readonly DBContext _context;
    private readonly IMapper _mapper;
    private readonly ILogger<NoticesController> _logger;

    public NoticesController(
        DBContext context,
        IMapper mapper,
        ILogger<NoticesController> logger)
    {
        _context = context;
        _mapper = mapper;
        _logger = logger;
    }

    // GET /api/notices
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<NoticeDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<IEnumerable<NoticeDto>>>> GetAll()
    {
        var list = await _context.Notices
            .AsNoTracking()
            .Include(n => n.Staff).ThenInclude(s => s.User)
            .OrderByDescending(n => n.DatePosted)
            .ToListAsync();

        var dtos = _mapper.Map<List<NoticeDto>>(list);
        return Ok(ApiResponse<IEnumerable<NoticeDto>>.Ok(dtos));
    }

    // GET /api/notices/5
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<NoticeDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<NoticeDto>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<NoticeDto>>> GetByID(int id)
    {
        var notice = await _context.Notices
            .AsNoTracking()
            .Include(n => n.Staff).ThenInclude(s => s.User)
            .FirstOrDefaultAsync(n => n.NoticeID == id);

        if (notice is null)
            return NotFound(ApiResponse<NoticeDto>.NotFound($"Notice {id} not found."));

        return Ok(ApiResponse<NoticeDto>.Ok(_mapper.Map<NoticeDto>(notice)));
    }

    // POST /api/notices
    [HttpPost]
    [Authorize(Roles = "Teacher,Admin")]
    [ProducesResponseType(typeof(ApiResponse<NoticeDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<NoticeDto>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<NoticeDto>>> CreateNotice([FromBody] CreateNoticeDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        // --- Resolve the posting staff member -----------------------------
        // Prefer a valid client-supplied StaffID; otherwise derive it from
        // the authenticated principal so the MVC form doesn't have to know it.
        int? staffId = dto.StaffID is > 0 ? dto.StaffID : null;

        if (staffId is null)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)
                         ?? User.FindFirstValue("sub");

            if (!string.IsNullOrEmpty(userId))
            {
                staffId = await _context.Staff
                    .AsNoTracking()
                    .Where(s => s.User.UserID.ToString() == userId)
                    .Select(s => (int?)s.StaffID)
                    .FirstOrDefaultAsync();
            }
        }

        if (staffId is null)
        {
            return BadRequest(ApiResponse<NoticeDto>.Fail(
                "Could not determine which staff member is posting this notice."));
        }

        if (!await _context.Staff.AnyAsync(s => s.StaffID == staffId.Value))
        {
            return BadRequest(ApiResponse<NoticeDto>.Fail(
                $"Staff {staffId} does not exist."));
        }
        // ------------------------------------------------------------------

        var notice = _mapper.Map<Notice>(dto);

        // Belt-and-braces: the DB column is NOT NULL, and AutoMapper will
        // silently leave this null if the DTO/entity property names ever drift.
        if (string.IsNullOrWhiteSpace(notice.NoticeName))
        {
            return BadRequest(ApiResponse<NoticeDto>.Fail("Notice title is required."));
        }

        notice.StaffID = staffId.Value;
        notice.DatePosted = DateTime.UtcNow;

        _context.Notices.Add(notice);
        await _context.SaveChangesAsync();

        var created = await _context.Notices
            .Include(n => n.Staff).ThenInclude(s => s.User)
            .FirstAsync(n => n.NoticeID == notice.NoticeID);

        _logger.LogInformation(
            "Notice {NoticeId} created by staff {StaffId}.",
            created.NoticeID, staffId.Value);

        return CreatedAtAction(
            nameof(GetByID),
            new { id = created.NoticeID },
            ApiResponse<NoticeDto>.Ok(_mapper.Map<NoticeDto>(created), "Notice created."));
    }

    // PUT /api/notices/5
    [HttpPut("{id:int}")]
    [Authorize(Roles = "Teacher,Admin")]
    [ProducesResponseType(typeof(ApiResponse<NoticeDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<NoticeDto>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<NoticeDto>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<NoticeDto>>> UpdateNotice(int id, [FromBody] UpdateNoticeDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        if (id != dto.NoticeID)
            return BadRequest(ApiResponse<NoticeDto>.Fail("ID mismatch."));

        var notice = await _context.Notices.FindAsync(id);
        if (notice is null)
            return NotFound(ApiResponse<NoticeDto>.NotFound($"Notice {id} not found."));

        if (string.IsNullOrWhiteSpace(dto.NoticeName))
            return BadRequest(ApiResponse<NoticeDto>.Fail("Notice title is required."));

        notice.NoticeName = dto.NoticeName;
        notice.Description = dto.Description;
        notice.NoticeType = dto.NoticeType;
        notice.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        var updated = await _context.Notices
            .Include(n => n.Staff).ThenInclude(s => s.User)
            .FirstAsync(n => n.NoticeID == id);

        _logger.LogInformation("Notice {NoticeId} updated.", id);

        return Ok(ApiResponse<NoticeDto>.Ok(_mapper.Map<NoticeDto>(updated), "Notice updated."));
    }

    // DELETE /api/notices/5
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<object>>> DeleteNotice(int id)
    {
        var notice = await _context.Notices.FindAsync(id);
        if (notice is null)
            return NotFound(ApiResponse<object>.NotFound($"Notice {id} not found."));

        _context.Notices.Remove(notice);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Notice {NoticeId} deleted.", id);

        return Ok(ApiResponse<object>.Ok(null, "Notice deleted."));
    }
}