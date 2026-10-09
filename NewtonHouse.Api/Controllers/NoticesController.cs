#nullable disable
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

    public NoticesController(DBContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    // GET /api/notices
    [HttpGet]
    public async Task<ActionResult<ApiResponse<IEnumerable<NoticeDto>>>> GetAll()
    {
        var list = await _context.Notices
            .AsNoTracking()
            .Include(n => n.Staff).ThenInclude(s => s.User)
            .OrderByDescending(n => n.DatePosted)
            .ToListAsync();

        return Ok(ApiResponse<IEnumerable<NoticeDto>>.Ok(_mapper.Map<List<NoticeDto>>(list)));
    }

    // GET /api/notices/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ApiResponse<NoticeDto>>> GetByID(int id)
    {
        var notice = await _context.Notices
            .AsNoTracking()
            .Include(n => n.Staff).ThenInclude(s => s.User)
            .FirstOrDefaultAsync(n => n.NoticeID == id);

        if (notice == null)
            return NotFound(ApiResponse<NoticeDto>.NotFound($"Notice {id} not found."));

        return Ok(ApiResponse<NoticeDto>.Ok(_mapper.Map<NoticeDto>(notice)));
    }

    // POST /api/notices
    [HttpPost]
    [Authorize(Roles = "Teacher,Admin")]
    public async Task<ActionResult<ApiResponse<NoticeDto>>> CreateNotice([FromBody] CreateNoticeDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        if (dto.StaffID.HasValue &&
            !await _context.Staff.AnyAsync(s => s.StaffID == dto.StaffID.Value))
            return BadRequest(ApiResponse<NoticeDto>.Fail($"Staff {dto.StaffID} does not exist."));

        var notice = _mapper.Map<Notice>(dto);
        notice.DatePosted = DateTime.UtcNow;

        _context.Notices.Add(notice);
        await _context.SaveChangesAsync();

        var created = await _context.Notices
            .Include(n => n.Staff).ThenInclude(s => s.User)
            .FirstAsync(n => n.NoticeID == notice.NoticeID);

        return CreatedAtAction(
            nameof(GetByID),
            new { id = created.NoticeID },
            ApiResponse<NoticeDto>.Ok(_mapper.Map<NoticeDto>(created), "Notice created."));
    }

    // PUT /api/notices/5
    [HttpPut("{id:int}")]
    [Authorize(Roles = "Teacher,Admin")]
    public async Task<ActionResult<ApiResponse<NoticeDto>>> EditNotice(int id, [FromBody] EditNoticeDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        if (id != dto.NoticeID) return BadRequest(ApiResponse<NoticeDto>.Fail("ID mismatch."));

        var notice = await _context.Notices.FindAsync(id);
        if (notice == null)
            return NotFound(ApiResponse<NoticeDto>.NotFound($"Notice {id} not found."));

        notice.NoticeName = dto.Title;
        notice.Description = dto.Description;
        notice.NoticeType = dto.NoticeType;
        notice.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        var updated = await _context.Notices
            .Include(n => n.Staff).ThenInclude(s => s.User)
            .FirstAsync(n => n.NoticeID == id);

        return Ok(ApiResponse<NoticeDto>.Ok(_mapper.Map<NoticeDto>(updated), "Notice updated."));
    }

    // DELETE /api/notices/5
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse<object>>> DeleteNotice(int id)
    {
        var notice = await _context.Notices.FindAsync(id);
        if (notice == null)
            return NotFound(ApiResponse<object>.NotFound($"Notice {id} not found."));

        _context.Notices.Remove(notice);
        await _context.SaveChangesAsync();
        return Ok(ApiResponse<object>.Ok(null, "Notice deleted."));
    }
}