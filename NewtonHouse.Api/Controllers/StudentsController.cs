#nullable disable
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NewtonHouse.Core.Data;
using NewtonHouse.Core.Dtos.Common;
using NewtonHouse.Core.Dtos.Student;
using NewtonHouse.Core.Models;

namespace NewtonHouse.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class StudentsController(DBContext context, IMapper mapper) : ControllerBase
{
    private readonly DBContext _context = context;
    private readonly IMapper _mapper = mapper;

    [HttpGet]
    public async Task<ActionResult<ApiResponse<IEnumerable<StudentDto>>>> GetAll()
    {
        var students = await _context.Students
            .AsNoTracking()
            .Include(s => s.User)
            .Include(s => s.Grade).ThenInclude(g => g.ClassTeacherStaff).ThenInclude(ct => ct.User)
            .ToListAsync();

        return Ok(ApiResponse<IEnumerable<StudentDto>>.Ok(_mapper.Map<List<StudentDto>>(students)));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ApiResponse<StudentDto>>> GetById(int id)
    {
        var student = await _context.Students
            .AsNoTracking()
            .Include(s => s.User)
            .Include(s => s.Grade).ThenInclude(g => g.ClassTeacherStaff).ThenInclude(ct => ct.User)
            .FirstOrDefaultAsync(s => s.StudentID == id);

        if (student == null)
            return NotFound(ApiResponse<StudentDto>.NotFound($"Student {id} not found."));

        return Ok(ApiResponse<StudentDto>.Ok(_mapper.Map<StudentDto>(student)));
    }
    [HttpGet("by-user/{userId:int}")]
    [AllowAnonymous]  // or [Authorize] — depends on how you want to secure it
    public async Task<ActionResult<ApiResponse<int?>>> GetStudentIdByUserId(int userId)
    {
        var studentId = await _context.Students
            .Where(s => s.UserID == userId)
            .Select(s => (int?)s.StudentID)
            .FirstOrDefaultAsync();

        return Ok(ApiResponse<int?>.Ok(studentId));
    }

    [HttpGet("by-parent-user/{userId:int}")]
    [AllowAnonymous]
    public async Task<ActionResult<ApiResponse<int?>>> GetFirstChildIdByParentUserId(int userId)
    {
        var studentId = await _context.Students
            .Where(s => s.Parents.Any(p => p.UserID == userId))
            .Select(s => (int?)s.StudentID)
            .FirstOrDefaultAsync();

        return Ok(ApiResponse<int?>.Ok(studentId));
    }
    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin,Teacher")]
    public async Task<ActionResult<ApiResponse<StudentDto>>> Update(int id, [FromBody] UpdateStudentDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        if (id != dto.StudentID) return BadRequest(ApiResponse<StudentDto>.Fail("ID mismatch."));

        var student = await _context.Students
            .Include(s => s.User)
            .FirstOrDefaultAsync(s => s.StudentID == id);

        if (student == null)
            return NotFound(ApiResponse<StudentDto>.NotFound($"Student {id} not found."));

        if (!await _context.Grades.AnyAsync(g => g.GradeID == dto.GradeID))
            return BadRequest(ApiResponse<StudentDto>.Fail($"Grade {dto.GradeID} does not exist."));

        student.User.Firstname = dto.Firstname;
        student.User.Lastname = dto.Lastname;
        student.User.Email = dto.Email;
        student.User.ModifiedAt = DateTime.UtcNow;

        student.DOB = dto.DOB;
        student.EnrolmentDate = dto.EnrolmentDate;
        student.GradeID = dto.GradeID;

        await _context.SaveChangesAsync();

        var updated = await _context.Students
            .Include(s => s.User)
            .Include(s => s.Grade).ThenInclude(g => g.ClassTeacherStaff).ThenInclude(ct => ct.User)
            .FirstAsync(s => s.StudentID == id);

        return Ok(ApiResponse<StudentDto>.Ok(_mapper.Map<StudentDto>(updated), "Student updated."));
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse<object>>> Delete(int id)
    {
        var student = await _context.Students.FindAsync(id);
        if (student == null)
            return NotFound(ApiResponse<object>.NotFound($"Student {id} not found."));

        _context.Students.Remove(student);
        await _context.SaveChangesAsync();
        return Ok(ApiResponse<object>.Ok(null, "Student deleted."));
    }
}