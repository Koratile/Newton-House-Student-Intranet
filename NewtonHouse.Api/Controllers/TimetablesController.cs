#nullable disable
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NewtonHouse.Core.Data;
using NewtonHouse.Core.Dtos.Common;
using NewtonHouse.Core.Dtos.Timetable;
using NewtonHouse.Core.Models;

namespace NewtonHouse.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TimetablesController : ControllerBase
{
    private readonly DBContext _context;
    private readonly IMapper _mapper;

    public TimetablesController(DBContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<IEnumerable<TimetableDto>>>> GetAll()
    {
        var list = await _context.Timetables
            .AsNoTracking()
            .Include(t => t.Grade)
            .Include(t => t.Subject)
            .Include(t => t.Staff).ThenInclude(s => s.User)
            .Include(t => t.Location)
            .OrderBy(t => t.GradeID).ThenBy(t => t.DayOfWeek).ThenBy(t => t.Period)
            .ToListAsync();

        return Ok(ApiResponse<IEnumerable<TimetableDto>>.Ok(_mapper.Map<List<TimetableDto>>(list)));
    }

    [HttpGet("grade/{gradeId:int}")]
    public async Task<ActionResult<ApiResponse<IEnumerable<TimetableDto>>>> GetByGrade(int gradeId)
    {
        var list = await _context.Timetables
            .AsNoTracking()
            .Where(t => t.GradeID == gradeId)
            .Include(t => t.Grade)
            .Include(t => t.Subject)
            .Include(t => t.Staff).ThenInclude(s => s.User)
            .Include(t => t.Location)
            .OrderBy(t => t.DayOfWeek).ThenBy(t => t.Period)
            .ToListAsync();

        return Ok(ApiResponse<IEnumerable<TimetableDto>>.Ok(_mapper.Map<List<TimetableDto>>(list)));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ApiResponse<TimetableDto>>> GetById(int id)
    {
        var t = await _context.Timetables
            .AsNoTracking()
            .Include(x => x.Grade)
            .Include(x => x.Subject)
            .Include(x => x.Staff).ThenInclude(s => s.User)
            .Include(x => x.Location)
            .FirstOrDefaultAsync(x => x.TimetableID == id);

        if (t is null)
            return NotFound(ApiResponse<TimetableDto>.NotFound($"Timetable {id} not found."));

        return Ok(ApiResponse<TimetableDto>.Ok(_mapper.Map<TimetableDto>(t)));
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse<TimetableDto>>> Create([FromBody] CreateTimetableDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var t = _mapper.Map<Timetable>(dto);
        _context.Timetables.Add(t);
        await _context.SaveChangesAsync();

        var created = await _context.Timetables
            .Include(x => x.Grade)
            .Include(x => x.Subject)
            .Include(x => x.Staff).ThenInclude(s => s.User)
            .Include(x => x.Location)
            .FirstAsync(x => x.TimetableID == t.TimetableID);

        return CreatedAtAction(nameof(GetById),
            new { id = created.TimetableID },
            ApiResponse<TimetableDto>.Ok(_mapper.Map<TimetableDto>(created), "Timetable entry created."));
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse<object>>> Delete(int id)
    {
        var t = await _context.Timetables.FindAsync(id);
        if (t is null)
            return NotFound(ApiResponse<object>.NotFound($"Timetable {id} not found."));

        _context.Timetables.Remove(t);
        await _context.SaveChangesAsync();
        return Ok(ApiResponse<object>.Ok(null, "Timetable entry deleted."));
    }
}