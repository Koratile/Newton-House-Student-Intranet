#nullable disable
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NewtonHouse.Core.Data;
using NewtonHouse.Core.Dtos.Common;
using NewtonHouse.Core.Dtos.TeacherComment;
using NewtonHouse.Core.Models;

namespace NewtonHouse.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TeacherCommentsController : ControllerBase
{
    private readonly DBContext _context;
    private readonly IMapper _mapper;

    public TeacherCommentsController(DBContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<IEnumerable<TeacherCommentDto>>>> GetAll()
    {
        var list = await _context.TeacherComments
            .AsNoTracking()
            .Include(c => c.Student).ThenInclude(s => s.User)
            .Include(c => c.Staff).ThenInclude(s => s.User)
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync();

        return Ok(ApiResponse<IEnumerable<TeacherCommentDto>>.Ok(_mapper.Map<List<TeacherCommentDto>>(list)));
    }

    [HttpGet("student/{studentId:int}")]
    public async Task<ActionResult<ApiResponse<IEnumerable<TeacherCommentDto>>>> GetByStudent(int studentId)
    {
        var list = await _context.TeacherComments
            .AsNoTracking()
            .Where(c => c.StudentID == studentId)
            .Include(c => c.Student).ThenInclude(s => s.User)
            .Include(c => c.Staff).ThenInclude(s => s.User)
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync();

        return Ok(ApiResponse<IEnumerable<TeacherCommentDto>>.Ok(_mapper.Map<List<TeacherCommentDto>>(list)));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ApiResponse<TeacherCommentDto>>> GetById(int id)
    {
        var c = await _context.TeacherComments
            .AsNoTracking()
            .Include(x => x.Student).ThenInclude(s => s.User)
            .Include(x => x.Staff).ThenInclude(s => s.User)
            .FirstOrDefaultAsync(x => x.CommentID == id);

        if (c is null)
            return NotFound(ApiResponse<TeacherCommentDto>.NotFound($"Comment {id} not found."));

        return Ok(ApiResponse<TeacherCommentDto>.Ok(_mapper.Map<TeacherCommentDto>(c)));
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Teacher")]
    public async Task<ActionResult<ApiResponse<TeacherCommentDto>>> Create([FromBody] CreateTeacherCommentDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        if (!await _context.Students.AnyAsync(s => s.StudentID == dto.StudentID))
            return BadRequest(ApiResponse<TeacherCommentDto>.Fail($"Student {dto.StudentID} does not exist."));
        if (!await _context.Staff.AnyAsync(s => s.StaffID == dto.StaffID))
            return BadRequest(ApiResponse<TeacherCommentDto>.Fail($"Staff {dto.StaffID} does not exist."));

        var c = _mapper.Map<TeacherComment>(dto);
        c.CreatedAt = DateTime.UtcNow;

        _context.TeacherComments.Add(c);
        await _context.SaveChangesAsync();

        var created = await _context.TeacherComments
            .Include(x => x.Student).ThenInclude(s => s.User)
            .Include(x => x.Staff).ThenInclude(s => s.User)
            .FirstAsync(x => x.CommentID == c.CommentID);

        return CreatedAtAction(nameof(GetById),
            new { id = created.CommentID },
            ApiResponse<TeacherCommentDto>.Ok(_mapper.Map<TeacherCommentDto>(created), "Comment created."));
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin,Teacher")]
    public async Task<ActionResult<ApiResponse<TeacherCommentDto>>> Update(int id, [FromBody] UpdateTeacherCommentDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        if (id != dto.CommentID) return BadRequest(ApiResponse<TeacherCommentDto>.Fail("ID mismatch."));

        var c = await _context.TeacherComments.FindAsync(id);
        if (c is null)
            return NotFound(ApiResponse<TeacherCommentDto>.NotFound($"Comment {id} not found."));

        c.CommentText = dto.CommentText;
        await _context.SaveChangesAsync();

        return Ok(ApiResponse<TeacherCommentDto>.Ok(_mapper.Map<TeacherCommentDto>(c), "Comment updated."));
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin,Teacher")]
    public async Task<ActionResult<ApiResponse<object>>> Delete(int id)
    {
        var c = await _context.TeacherComments.FindAsync(id);
        if (c is null)
            return NotFound(ApiResponse<object>.NotFound($"Comment {id} not found."));

        _context.TeacherComments.Remove(c);
        await _context.SaveChangesAsync();
        return Ok(ApiResponse<object>.Ok(null, "Comment deleted."));
    }
}