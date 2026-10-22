#nullable disable
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NewtonHouse.Core.Data;
using NewtonHouse.Core.Dtos.Common;
using NewtonHouse.Core.Dtos.Location;
using NewtonHouse.Core.Dtos.Media;
using NewtonHouse.Core.Dtos.Notice;
using NewtonHouse.Core.Models;
using System.Security.Claims;

namespace NewtonHouse.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class OperationsController(DBContext context) : ControllerBase
{
    private readonly DBContext _context = context;

    [HttpGet("notices")]
    public async Task<ActionResult<ApiResponse<IEnumerable<NoticeDto>>>> GetNotices()
    {
        var list = await _context.Notices.AsNoTracking().OrderByDescending(n => n.DatePosted)
            .Select(n => new NoticeDto { NoticeID = n.NoticeID, NoticeName = n.NoticeName, NoticeType = n.NoticeType, Description = n.Description, DatePosted = n.DatePosted, IsPinned = n.IsPinned, StaffName = n.Staff != null ? n.Staff.User.FullName : "Admin" }).ToListAsync();
        return Ok(ApiResponse<IEnumerable<NoticeDto>>.Ok(list));
    }

    [HttpPost("notices")]
    [Authorize(Roles = "Admin,Teacher,HeadOfDepartment")]
    public async Task<ActionResult<ApiResponse<object>>> CreateNotice([FromBody] CreateNoticeDto dto)
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        int? staffId = int.TryParse(userIdStr, out var uid) ? await _context.Staff.Where(s => s.UserID == uid).Select(s => (int?)s.StaffID).FirstOrDefaultAsync() : null;
        if (staffId is null) return BadRequest(ApiResponse<object>.Fail("Only staff members can post notices."));

        _context.Notices.Add(new Notice { NoticeName = dto.NoticeName, NoticeType = dto.NoticeType, Description = dto.Description, IsPinned = dto.IsPinned, StaffID = staffId.Value, DatePosted = DateTime.UtcNow });
        await _context.SaveChangesAsync();
        return Ok(ApiResponse<object>.Ok(null, "Notice created."));
    }

    [HttpGet("media")]
    public async Task<ActionResult<ApiResponse<IEnumerable<MediaDto>>>> GetMedia()
    {
        var list = await _context.Media.AsNoTracking().OrderByDescending(m => m.UploadedAt)
            .Select(m => new MediaDto { MediaID = m.MediaID, FileURL = m.FileURL, MediaType = m.MediaType, Description = m.Description, GradeName = m.Grade != null ? m.Grade.GradeLevel + " " + m.Grade.ClassSymbol : null, UploadedAt = m.UploadedAt }).ToListAsync();
        return Ok(ApiResponse<IEnumerable<MediaDto>>.Ok(list));
    }

    [HttpGet("locations")]
    public async Task<ActionResult<ApiResponse<IEnumerable<LocationDto>>>> GetLocations()
    {
        var list = await _context.Locations.AsNoTracking().OrderBy(l => l.LocationName)
            .Select(l => new LocationDto { LocationID = l.LocationID, LocationName = l.LocationName, LocationType = l.LocationType, MapURL = l.MapURL }).ToListAsync();
        return Ok(ApiResponse<IEnumerable<LocationDto>>.Ok(list));
    }
}