#nullable disable
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NewtonHouse.Core.Data;
using NewtonHouse.Core.Dtos.Common;
using NewtonHouse.Core.Dtos.Subject;
using NewtonHouse.Core.Models;

namespace NewtonHouse.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class SubjectsController : ControllerBase
{
    private readonly DBContext _context;
    private readonly IMapper _mapper;

    public SubjectsController(DBContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<IEnumerable<SubjectDto>>>> GetAll()
    {
        var list = await _context.Subjects
            .AsNoTracking()
            .ToListAsync();

        return Ok(ApiResponse<IEnumerable<SubjectDto>>.Ok(_mapper.Map<List<SubjectDto>>(list)));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ApiResponse<SubjectDto>>> GetById(int id)
    {
        var subject = await _context.Subjects
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.SubjectID == id);

        if (subject is null)
            return NotFound(ApiResponse<SubjectDto>.NotFound($"Subject {id} not found."));

        return Ok(ApiResponse<SubjectDto>.Ok(_mapper.Map<SubjectDto>(subject)));
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Teacher")]
    public async Task<ActionResult<ApiResponse<SubjectDto>>> Create([FromBody] CreateSubjectDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var subject = _mapper.Map<Subject>(dto);
        _context.Subjects.Add(subject);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById),
            new { id = subject.SubjectID },
            ApiResponse<SubjectDto>.Ok(_mapper.Map<SubjectDto>(subject), "Subject created."));
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin,Teacher")]
    public async Task<ActionResult<ApiResponse<SubjectDto>>> Update(int id, [FromBody] UpdateSubjectDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        if (id != dto.SubjectID) return BadRequest(ApiResponse<SubjectDto>.Fail("ID mismatch."));

        var subject = await _context.Subjects.FindAsync(id);
        if (subject is null)
            return NotFound(ApiResponse<SubjectDto>.NotFound($"Subject {id} not found."));

        subject.SubjectType = dto.SubjectType;
        subject.Description = dto.Description;

        await _context.SaveChangesAsync();

        return Ok(ApiResponse<SubjectDto>.Ok(_mapper.Map<SubjectDto>(subject), "Subject updated."));
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse<object>>> Delete(int id)
    {
        var subject = await _context.Subjects.FindAsync(id);
        if (subject is null)
            return NotFound(ApiResponse<object>.NotFound($"Subject {id} not found."));

        _context.Subjects.Remove(subject);
        await _context.SaveChangesAsync();
        return Ok(ApiResponse<object>.Ok(null, "Subject deleted."));
    }
}