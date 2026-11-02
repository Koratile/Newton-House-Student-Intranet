#nullable disable
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NewtonHouse.Core.Data;
using NewtonHouse.Core.Dtos.Common;
using NewtonHouse.Core.Dtos.Media;
using NewtonHouse.Core.Dtos.Operations;
using NewtonHouse.Core.Models;
using System.Security.Claims;

namespace NewtonHouse.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class OperationsController(DBContext context, IMapper mapper) : ControllerBase
{
    private readonly DBContext _context = context;
    private readonly IMapper _mapper = mapper;

    // =====================================
    // CALENDAR EVENTS
    // =====================================
    [HttpGet("events")]
    public async Task<ActionResult<ApiResponse<IEnumerable<EventDto>>>> GetEvents()
    {
        var isStaff = User.IsInRole("Admin") || User.IsInRole("Teacher") || User.IsInRole("HeadOfDepartment");

        var query = _context.CalendarEvents
            .Include(e => e.CreatedByStaff).ThenInclude(s => s.User)
            .AsNoTracking()
            .AsQueryable();

        if (!isStaff) query = query.Where(e => e.IsPublic);

        var events = await query.OrderBy(e => e.EventDate).ToListAsync();

        // ✅ FIXED: return DTOs, not EF entities (avoids leaking nav graphs / cycle)
        var dtos = _mapper.Map<List<EventDto>>(events);
        return Ok(ApiResponse<IEnumerable<EventDto>>.Ok(dtos));
    }

    [HttpPost("events")]
    [Authorize(Roles = "Admin,HeadOfDepartment")]
    public async Task<ActionResult<ApiResponse<EventDto>>> CreateEvent([FromBody] CreateEventDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var staff = await _context.Staff.FirstOrDefaultAsync(s => s.UserID == userId);
        if (staff == null) return BadRequest(ApiResponse<EventDto>.Fail("Only staff can create events."));

        var entity = new CalendarEvent
        {
            Title = dto.Title,
            Subtitle = dto.Subtitle,
            EventType = dto.EventType,
            Color = dto.Color,
            EventDate = dto.EventDate,
            Location = dto.Location,
            IsPublic = dto.IsPublic,
            CreatedByStaffID = staff.StaffID,
            CreatedAt = DateTime.UtcNow
        };

        _context.CalendarEvents.Add(entity);
        await _context.SaveChangesAsync();

        // Re-fetch with nav so CreatedByStaffName is populated
        var created = await _context.CalendarEvents
            .Include(e => e.CreatedByStaff).ThenInclude(s => s.User)
            .FirstAsync(e => e.EventID == entity.EventID);

        return Ok(ApiResponse<EventDto>.Ok(_mapper.Map<EventDto>(created), "Event created."));
    }

    // =====================================
    // NOTICES
    // =====================================
    [HttpGet("notices")]
    public async Task<ActionResult<ApiResponse<IEnumerable<NoticeDto>>>> GetNotices()
    {
        var list = await _context.Notices.AsNoTracking()
            .OrderByDescending(n => n.DatePosted)
            .Select(n => new NoticeDto
            {
                NoticeID = n.NoticeID,
                NoticeName = n.NoticeName,
                NoticeType = n.NoticeType,
                Description = n.Description,
                StaffID = n.StaffID,
                StaffName = n.Staff != null ? n.Staff.User.FullName : "Admin",
                GradeID = n.GradeID,
                // ✅ FIXED: include GradeLevel (matches NoticeDto)
                GradeLevel = n.Grade != null ? n.Grade.GradeLevel : null,
                DatePosted = n.DatePosted,
                IsPinned = n.IsPinned
            })
            .ToListAsync();

        return Ok(ApiResponse<IEnumerable<NoticeDto>>.Ok(list));
    }

    [HttpPost("notices")]
    [Authorize(Roles = "Admin,Teacher,HeadOfDepartment")]
    public async Task<ActionResult<ApiResponse<object>>> CreateNotice([FromBody] CreateNoticeDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.NoticeName))
            return BadRequest(ApiResponse<object>.Fail("Title is required."));

        if (string.IsNullOrWhiteSpace(dto.Description))
            return BadRequest(ApiResponse<object>.Fail("Description is required."));

        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        int? staffId = int.TryParse(userIdStr, out var uid)
            ? await _context.Staff.Where(s => s.UserID == uid).Select(s => (int?)s.StaffID).FirstOrDefaultAsync()
            : null;

        if (staffId is null)
            return BadRequest(ApiResponse<object>.Fail("Only staff members can post notices."));

        _context.Notices.Add(new Notice
        {
            NoticeName = dto.NoticeName,
            NoticeType = dto.NoticeType,
            Description = dto.Description,
            IsPinned = dto.IsPinned,
            StaffID = staffId.Value,
            GradeID = dto.GradeID,          // ✅ FIXED: honour optional GradeID
            DatePosted = DateTime.UtcNow
        });

        await _context.SaveChangesAsync();
        return Ok(ApiResponse<object>.Ok(null, "Notice created."));
    }

    [HttpGet("notices/{id:int}")]
    public async Task<ActionResult<ApiResponse<NoticeDto>>> GetNotice(int id)
    {
        var n = await _context.Notices
            .Include(x => x.Staff).ThenInclude(s => s.User)
            .Include(x => x.Grade)
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.NoticeID == id);

        if (n is null) return NotFound(ApiResponse<NoticeDto>.NotFound("Notice not found."));

        var dto = new NoticeDto
        {
            NoticeID = n.NoticeID,
            NoticeName = n.NoticeName,
            NoticeType = n.NoticeType,
            Description = n.Description,
            StaffID = n.StaffID,
            StaffName = n.Staff != null ? n.Staff.User.FullName : "Admin",
            GradeID = n.GradeID,
            // ✅ FIXED: populate GradeLevel
            GradeLevel = n.Grade != null ? n.Grade.GradeLevel : null,
            DatePosted = n.DatePosted,
            IsPinned = n.IsPinned
        };
        return Ok(ApiResponse<NoticeDto>.Ok(dto));
    }

    [HttpPut("notices/{id:int}")]
    [Authorize(Roles = "Admin,Teacher,HeadOfDepartment")]
    public async Task<ActionResult<ApiResponse<object>>> UpdateNotice(int id, [FromBody] UpdateNoticeDto dto)
    {
        if (id != dto.NoticeID) return BadRequest(ApiResponse<object>.Fail("ID mismatch."));

        var notice = await _context.Notices.FindAsync(id);
        if (notice is null) return NotFound(ApiResponse<object>.NotFound("Notice not found."));

        notice.NoticeName = dto.NoticeName;
        notice.NoticeType = dto.NoticeType;
        notice.Description = dto.Description;
        notice.IsPinned = dto.IsPinned;
        notice.GradeID = dto.GradeID;      // ✅ FIXED: allow updating GradeID

        await _context.SaveChangesAsync();
        return Ok(ApiResponse<object>.Ok(null, "Notice updated."));
    }

    [HttpDelete("notices/{id:int}")]
    [Authorize(Roles = "Admin,Teacher,HeadOfDepartment")]
    public async Task<ActionResult<ApiResponse<object>>> DeleteNotice(int id)
    {
        var notice = await _context.Notices.FindAsync(id);
        if (notice is null) return NotFound(ApiResponse<object>.NotFound("Notice not found."));

        _context.Notices.Remove(notice);
        await _context.SaveChangesAsync();
        return Ok(ApiResponse<object>.Ok(null, "Notice deleted."));
    }

    // =====================================
    // GALLERY / MEDIA
    // =====================================
    [HttpGet]
    public async Task<ActionResult<ApiResponse<IEnumerable<MediaDto>>>> GetAll()
    {
        // ✅ FIXED: include UploadedByStaff so UploadedByStaffName is populated
        var list = await _context.Media
            .AsNoTracking()
            .Include(m => m.Grade)
            .Include(m => m.UploadedByStaff).ThenInclude(s => s.User)
            .OrderByDescending(m => m.UploadedAt)
            .ToListAsync();

        return Ok(ApiResponse<IEnumerable<MediaDto>>.Ok(_mapper.Map<List<MediaDto>>(list)));
    }

    [HttpGet("type/{mediaType}")]
    public async Task<ActionResult<ApiResponse<IEnumerable<MediaDto>>>> GetByType([FromRoute] string mediaType)
    {
        var needle = (mediaType ?? string.Empty).ToLowerInvariant();

        var list = await _context.Media
            .AsNoTracking()
            .Include(m => m.Grade)
            .Include(m => m.UploadedByStaff).ThenInclude(s => s.User)
            .Where(m => m.MediaType != null && m.MediaType.ToLower() == needle)
            .OrderByDescending(m => m.UploadedAt)
            .ToListAsync();

        return Ok(ApiResponse<IEnumerable<MediaDto>>.Ok(_mapper.Map<List<MediaDto>>(list)));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ApiResponse<MediaDto>>> GetById(int id)
    {
        var media = await _context.Media
            .AsNoTracking()
            .Include(m => m.Grade)
            .Include(m => m.UploadedByStaff).ThenInclude(s => s.User)
            .FirstOrDefaultAsync(m => m.MediaID == id);

        if (media is null)
            return NotFound(ApiResponse<MediaDto>.NotFound($"Media {id} not found."));

        return Ok(ApiResponse<MediaDto>.Ok(_mapper.Map<MediaDto>(media)));
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse<MediaDto>>> Create([FromBody] CreateMediaDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        if (dto.GradeID.HasValue &&
            !await _context.Grades.AnyAsync(g => g.GradeID == dto.GradeID.Value))
            return BadRequest(ApiResponse<MediaDto>.Fail($"Grade {dto.GradeID} does not exist."));

        var media = _mapper.Map<Media>(dto);
        media.UploadedAt = DateTime.UtcNow;

        _context.Media.Add(media);
        await _context.SaveChangesAsync();

        // ✅ FIXED: re-fetch with full includes for complete DTO
        var created = await _context.Media
            .Include(m => m.Grade)
            .Include(m => m.UploadedByStaff).ThenInclude(s => s.User)
            .FirstAsync(m => m.MediaID == media.MediaID);

        return CreatedAtAction(nameof(GetById),
            new { id = created.MediaID },
            ApiResponse<MediaDto>.Ok(_mapper.Map<MediaDto>(created), "Media created."));
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse<MediaDto>>> Update(int id, [FromBody] CreateMediaDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var media = await _context.Media.FindAsync(id);
        if (media is null)
            return NotFound(ApiResponse<MediaDto>.NotFound($"Media {id} not found."));

        media.Description = dto.Description;
        media.FileURL = dto.FileURL;
        media.MediaType = dto.MediaType;
        media.GradeID = dto.GradeID;
        media.EventDate = dto.EventDate;   // ✅ FIXED: previously dropped

        await _context.SaveChangesAsync();

        // ✅ FIXED: re-fetch with includes for complete DTO (was returning nulls)
        var updated = await _context.Media
            .Include(m => m.Grade)
            .Include(m => m.UploadedByStaff).ThenInclude(s => s.User)
            .FirstAsync(m => m.MediaID == media.MediaID);

        return Ok(ApiResponse<MediaDto>.Ok(_mapper.Map<MediaDto>(updated), "Media updated."));
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse<object>>> Delete(int id)
    {
        var media = await _context.Media.FindAsync(id);
        if (media is null)
            return NotFound(ApiResponse<object>.NotFound($"Media {id} not found."));

        _context.Media.Remove(media);
        await _context.SaveChangesAsync();
        return Ok(ApiResponse<object>.Ok(null, "Media deleted."));
    }

    [HttpGet("locations")]
    public async Task<ActionResult<ApiResponse<IEnumerable<LocationDto>>>> GetLocations()
    {
        var list = await _context.Locations.AsNoTracking()
            .OrderBy(l => l.Name)
            .Select(l => new LocationDto
            {
                LocationID = l.LocationID,
                Name = l.Name,
                Description = l.Description,
                MapURL = l.MapURL          // ✅ FIXED: was missing
            })
            .ToListAsync();

        return Ok(ApiResponse<IEnumerable<LocationDto>>.Ok(list));
    }
}