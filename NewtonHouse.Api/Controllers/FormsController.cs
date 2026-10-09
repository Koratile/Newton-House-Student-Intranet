#nullable disable
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NewtonHouse.Core.Data;
using NewtonHouse.Core.Dtos.Common;
using NewtonHouse.Core.Dtos.Form;
using NewtonHouse.Core.Models;

namespace NewtonHouse.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class FormsController : ControllerBase
{
    private readonly DBContext _context;
    private readonly IMapper _mapper;

    public FormsController(DBContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<IEnumerable<FormDto>>>> GetAll()
    {
        var forms = await _context.Forms
            .AsNoTracking()
            .Include(f => f.SignedForms)
            .OrderBy(f => f.FormType)
            .ToListAsync();

        var dtos = forms.Select(f =>
        {
            var dto = _mapper.Map<FormDto>(f);
            dto.SignedCount = f.SignedForms?.Count ?? 0;
            return dto;
        }).ToList();

        return Ok(ApiResponse<IEnumerable<FormDto>>.Ok(dtos));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ApiResponse<FormDto>>> GetById(int id)
    {
        var form = await _context.Forms
            .AsNoTracking()
            .Include(f => f.SignedForms)
            .FirstOrDefaultAsync(f => f.FormID == id);

        if (form is null)
            return NotFound(ApiResponse<FormDto>.NotFound($"Form {id} not found."));

        var dto = _mapper.Map<FormDto>(form);
        dto.SignedCount = form.SignedForms?.Count ?? 0;
        return Ok(ApiResponse<FormDto>.Ok(dto));
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Teacher")]
    public async Task<ActionResult<ApiResponse<FormDto>>> Create([FromBody] CreateFormDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var form = _mapper.Map<Form>(dto);
        _context.Forms.Add(form);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById),
            new { id = form.FormID },
            ApiResponse<FormDto>.Ok(_mapper.Map<FormDto>(form), "Form created."));
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin,Teacher")]
    public async Task<ActionResult<ApiResponse<FormDto>>> Update(int id, [FromBody] UpdateFormDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        if (id != dto.FormID) return BadRequest(ApiResponse<FormDto>.Fail("ID mismatch."));

        var form = await _context.Forms.FindAsync(id);
        if (form is null)
            return NotFound(ApiResponse<FormDto>.NotFound($"Form {id} not found."));

        form.DigitalForm = dto.DigitalForm;
        form.FormType = dto.FormType;

        await _context.SaveChangesAsync();
        return Ok(ApiResponse<FormDto>.Ok(_mapper.Map<FormDto>(form), "Form updated."));
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse<object>>> Delete(int id)
    {
        var form = await _context.Forms.FindAsync(id);
        if (form is null)
            return NotFound(ApiResponse<object>.NotFound($"Form {id} not found."));

        _context.Forms.Remove(form);
        await _context.SaveChangesAsync();
        return Ok(ApiResponse<object>.Ok(null, "Form deleted."));
    }
}