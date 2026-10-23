#nullable disable
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NewtonHouse.Core.Data;
using NewtonHouse.Core.Dtos.Common;
using NewtonHouse.Core.Dtos.Media;
using NewtonHouse.Core.Models;

namespace NewtonHouse.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class MediaController(DBContext context, IMapper mapper) : ControllerBase
{
    private readonly DBContext _context = context;
    private readonly IMapper _mapper = mapper;

    [HttpGet]
    public async Task<ActionResult<ApiResponse<IEnumerable<MediaDto>>>> GetAll()
    {
        var list = await _context.Media
            .AsNoTracking()
            .Include(m => m.Grade)
            .OrderByDescending(m => m.UploadedAt)
            .ToListAsync();

        return Ok(ApiResponse<IEnumerable<MediaDto>>.Ok(_mapper.Map<List<MediaDto>>(list)));
    }

    // GET: api/media/type/Document
    [HttpGet("type/{mediaType}")]
    public async Task<ActionResult<ApiResponse<IEnumerable<MediaDto>>>> GetByType(string mediaType)
    {
        var list = await _context.Media
            .AsNoTracking()
            .Include(m => m.Grade)
            .Where(m => m.MediaType.ToLower() == mediaType.ToLower())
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
            .FirstOrDefaultAsync(m => m.MediaID == id);

        if (media is null)
            return NotFound(ApiResponse<MediaDto>.NotFound($"Media {id} not found."));

        return Ok(ApiResponse<MediaDto>.Ok(_mapper.Map<MediaDto>(media)));
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Teacher")]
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

        var created = await _context.Media
            .Include(m => m.Grade)
            .FirstAsync(m => m.MediaID == media.MediaID);

        return CreatedAtAction(nameof(GetById),
            new { id = created.MediaID },
            ApiResponse<MediaDto>.Ok(_mapper.Map<MediaDto>(created), "Media created."));
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin,Teacher")]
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

        await _context.SaveChangesAsync();
        return Ok(ApiResponse<MediaDto>.Ok(_mapper.Map<MediaDto>(media), "Media updated."));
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
}