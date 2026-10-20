#nullable disable
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NewtonHouse.Core.Data;
using NewtonHouse.Core.Dtos.Academic;
using NewtonHouse.Core.Dtos.Common;
using NewtonHouse.Core.Models;

namespace NewtonHouse.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class GradesController : ControllerBase
{
    private readonly DBContext _context;
    private readonly IMapper _mapper;

    public GradesController(DBContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<IEnumerable<GradeDto>>>> GetAll()
    {
        var grades = await _context.Grades
            .AsNoTracking()
            .Include(g => g.ClassTeacherStaff).ThenInclude(s => s.User)
            .Include(g => g.Students)
            .OrderBy(g => g.GradeLevel).ThenBy(g => g.ClassSymbol)
            .ToListAsync();

        var dtos = grades.Select(g =>
        {
            var dto = _mapper.Map<GradeDto>(g);
            dto.StudentCount = g.Students?.Count ?? 0;
            dto.ClassTeacherName = g.ClassTeacherStaff?.User is not null
                ? (g.ClassTeacherStaff.User.Firstname + " " + g.ClassTeacherStaff.User.Lastname).Trim()
                : null;
            return dto;
        }).ToList();

        return Ok(ApiResponse<IEnumerable<GradeDto>>.Ok(dtos));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ApiResponse<GradeDto>>> GetById(int id)
    {
        var grade = await _context.Grades
            .AsNoTracking()
            .Include(g => g.ClassTeacherStaff).ThenInclude(s => s.User)
            .Include(g => g.Students)
            .FirstOrDefaultAsync(g => g.GradeID == id);

        if (grade is null)
            return NotFound(ApiResponse<GradeDto>.NotFound($"Grade {id} not found."));

        var dto = _mapper.Map<GradeDto>(grade);
        dto.StudentCount = grade.Students?.Count ?? 0;
        dto.ClassTeacherName = grade.ClassTeacherStaff?.User is not null
            ? (grade.ClassTeacherStaff.User.Firstname + " " + grade.ClassTeacherStaff.User.Lastname).Trim()
            : null;

        return Ok(ApiResponse<GradeDto>.Ok(dto));
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse<GradeDto>>> Create([FromBody] CreateGradeDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        if (dto.ClassTeacherStaffID.HasValue &&
            !await _context.Staff.AnyAsync(s => s.StaffID == dto.ClassTeacherStaffID.Value))
            return BadRequest(ApiResponse<GradeDto>.Fail($"Staff {dto.ClassTeacherStaffID} does not exist."));

        var grade = _mapper.Map<Grade>(dto);
        _context.Grades.Add(grade);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById),
            new { id = grade.GradeID },
            ApiResponse<GradeDto>.Ok(_mapper.Map<GradeDto>(grade), "Grade created."));
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse<GradeDto>>> Update(int id, [FromBody] UpdateGradeDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        if (id != dto.GradeID) return BadRequest(ApiResponse<GradeDto>.Fail("ID mismatch."));

        var grade = await _context.Grades.FindAsync(id);
        if (grade is null)
            return NotFound(ApiResponse<GradeDto>.NotFound($"Grade {id} not found."));

        grade.GradeLevel = dto.GradeLevel;
        grade.ClassSymbol = dto.ClassSymbol;
        grade.ClassTeacherStaffID = dto.ClassTeacherStaffID;

        await _context.SaveChangesAsync();
        return Ok(ApiResponse<GradeDto>.Ok(_mapper.Map<GradeDto>(grade), "Grade updated."));
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse<object>>> Delete(int id)
    {
        var grade = await _context.Grades.FindAsync(id);
        if (grade is null)
            return NotFound(ApiResponse<object>.NotFound($"Grade {id} not found."));

        _context.Grades.Remove(grade);
        await _context.SaveChangesAsync();
        return Ok(ApiResponse<object>.Ok(null, "Grade deleted."));
    }
}