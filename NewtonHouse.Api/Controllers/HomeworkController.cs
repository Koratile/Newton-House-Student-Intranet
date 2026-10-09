#nullable disable
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NewtonHouse.Core.Data;
using NewtonHouse.Core.Dtos.Common;
using NewtonHouse.Core.Dtos.Homework;
using NewtonHouse.Core.Models;

namespace NewtonHouse.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class HomeworkController : ControllerBase
{
    private readonly DBContext _context;
    private readonly IMapper _mapper;

    public HomeworkController(DBContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<IEnumerable<HomeworkDto>>>> GetAll()
    {
        var list = await _context.Homeworks
            .AsNoTracking()
            .Include(h => h.Subject)
            .Include(h => h.Grade)
            .OrderByDescending(h => h.DueDate)
            .ToListAsync();

        return Ok(ApiResponse<IEnumerable<HomeworkDto>>.Ok(_mapper.Map<List<HomeworkDto>>(list)));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ApiResponse<HomeworkDto>>> GetById(int id)
    {
        var hw = await _context.Homeworks
            .AsNoTracking()
            .Include(h => h.Subject)
            .Include(h => h.Grade)
            .FirstOrDefaultAsync(h => h.HomeworkID == id);

        if (hw is null)
            return NotFound(ApiResponse<HomeworkDto>.NotFound($"Homework {id} not found."));

        return Ok(ApiResponse<HomeworkDto>.Ok(_mapper.Map<HomeworkDto>(hw)));
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Teacher")]
    public async Task<ActionResult<ApiResponse<HomeworkDto>>> Create([FromBody] CreateHomeworkDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        if (!await _context.Subjects.AnyAsync(s => s.SubjectID == dto.SubjectID))
            return BadRequest(ApiResponse<HomeworkDto>.Fail($"Subject {dto.SubjectID} does not exist."));
        if (!await _context.Grades.AnyAsync(g => g.GradeID == dto.GradeID))
            return BadRequest(ApiResponse<HomeworkDto>.Fail($"Grade {dto.GradeID} does not exist."));

        var hw = _mapper.Map<Homework>(dto);
        hw.CreatedAt = DateTime.UtcNow;
        _context.Homeworks.Add(hw);
        await _context.SaveChangesAsync();

        var created = await _context.Homeworks
            .Include(h => h.Subject)
            .Include(h => h.Grade)
            .FirstAsync(h => h.HomeworkID == hw.HomeworkID);

        return CreatedAtAction(nameof(GetById),
            new { id = created.HomeworkID },
            ApiResponse<HomeworkDto>.Ok(_mapper.Map<HomeworkDto>(created), "Homework created."));
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin,Teacher")]
    public async Task<ActionResult<ApiResponse<HomeworkDto>>> Update(int id, [FromBody] UpdateHomeworkDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        if (id != dto.HomeworkID) return BadRequest(ApiResponse<HomeworkDto>.Fail("ID mismatch."));

        var hw = await _context.Homeworks.FindAsync(id);
        if (hw is null)
            return NotFound(ApiResponse<HomeworkDto>.NotFound($"Homework {id} not found."));

        hw.SubjectID = dto.SubjectID;
        hw.GradeID = dto.GradeID;
        hw.Title = dto.Title;
        hw.Description = dto.Description;
        hw.DueDate = dto.DueDate;

        await _context.SaveChangesAsync();
        return Ok(ApiResponse<HomeworkDto>.Ok(_mapper.Map<HomeworkDto>(hw), "Homework updated."));
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse<object>>> Delete(int id)
    {
        var hw = await _context.Homeworks.FindAsync(id);
        if (hw is null)
            return NotFound(ApiResponse<object>.NotFound($"Homework {id} not found."));

        _context.Homeworks.Remove(hw);
        await _context.SaveChangesAsync();
        return Ok(ApiResponse<object>.Ok(null, "Homework deleted."));
    }
}