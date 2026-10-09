#nullable disable
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NewtonHouse.Core.Data;
using NewtonHouse.Core.Dtos.Common;
using NewtonHouse.Core.Dtos.SignedForm;
using NewtonHouse.Core.Models;

namespace NewtonHouse.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class SignedFormsController : ControllerBase
{
    private readonly DBContext _context;
    private readonly IMapper _mapper;

    public SignedFormsController(DBContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<IEnumerable<SignedFormDto>>>> GetAll()
    {
        var list = await _context.SignedForms
            .AsNoTracking()
            .Include(s => s.Form)
            .Include(s => s.Student).ThenInclude(st => st.User)
            .Include(s => s.Parent).ThenInclude(p => p.User)
            .OrderByDescending(s => s.SignedDate)
            .ToListAsync();

        return Ok(ApiResponse<IEnumerable<SignedFormDto>>.Ok(_mapper.Map<List<SignedFormDto>>(list)));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ApiResponse<SignedFormDto>>> GetById(int id)
    {
        var sf = await _context.SignedForms
            .AsNoTracking()
            .Include(s => s.Form)
            .Include(s => s.Student).ThenInclude(st => st.User)
            .Include(s => s.Parent).ThenInclude(p => p.User)
            .FirstOrDefaultAsync(s => s.SignedFormID == id);

        if (sf is null)
            return NotFound(ApiResponse<SignedFormDto>.NotFound($"Signed form {id} not found."));

        return Ok(ApiResponse<SignedFormDto>.Ok(_mapper.Map<SignedFormDto>(sf)));
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Teacher,Parent")]
    public async Task<ActionResult<ApiResponse<SignedFormDto>>> Create([FromBody] CreateSignedFormDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        if (!await _context.Forms.AnyAsync(f => f.FormID == dto.FormID))
            return BadRequest(ApiResponse<SignedFormDto>.Fail($"Form {dto.FormID} does not exist."));
        if (!await _context.Students.AnyAsync(s => s.StudentID == dto.StudentID))
            return BadRequest(ApiResponse<SignedFormDto>.Fail($"Student {dto.StudentID} does not exist."));
        if (!await _context.Parents.AnyAsync(p => p.ParentID == dto.ParentID))
            return BadRequest(ApiResponse<SignedFormDto>.Fail($"Parent {dto.ParentID} does not exist."));

        var sf = _mapper.Map<SignedForm>(dto);
        sf.SignedDate = DateTime.UtcNow;
        _context.SignedForms.Add(sf);
        await _context.SaveChangesAsync();

        var created = await _context.SignedForms
            .Include(s => s.Form)
            .Include(s => s.Student).ThenInclude(st => st.User)
            .Include(s => s.Parent).ThenInclude(p => p.User)
            .FirstAsync(s => s.SignedFormID == sf.SignedFormID);

        return CreatedAtAction(nameof(GetById),
            new { id = created.SignedFormID },
            ApiResponse<SignedFormDto>.Ok(_mapper.Map<SignedFormDto>(created), "Signed form saved."));
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse<object>>> Delete(int id)
    {
        var sf = await _context.SignedForms.FindAsync(id);
        if (sf is null)
            return NotFound(ApiResponse<object>.NotFound($"Signed form {id} not found."));

        _context.SignedForms.Remove(sf);
        await _context.SaveChangesAsync();
        return Ok(ApiResponse<object>.Ok(null, "Signed form deleted."));
    }
}