#nullable disable
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NewtonHouse.Core.Data;
using NewtonHouse.Core.Dtos.Common;
using NewtonHouse.Core.Dtos.Student;
using NewtonHouse.Core.Models;
using Org.BouncyCastle.Crypto.Generators;

namespace NewtonHouse.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class StudentsController : ControllerBase
{
    private readonly DBContext _context;
    private readonly IMapper _mapper;

    public StudentsController(DBContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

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

    [HttpPost]
    [Authorize(Roles = "Admin,Teacher")]
    public async Task<ActionResult<ApiResponse<StudentDto>>> Create([FromBody] CreateStudentDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        if (!await _context.Grades.AnyAsync(g => g.GradeID == dto.GradeID))
            return BadRequest(ApiResponse<StudentDto>.Fail($"Grade {dto.GradeID} does not exist."));

        if (await _context.Users.AnyAsync(u => u.Username == dto.Username))
            return BadRequest(ApiResponse<StudentDto>.Fail("Username already exists."));

        if (await _context.Users.AnyAsync(u => u.Email == dto.Email))
            return BadRequest(ApiResponse<StudentDto>.Fail("Email already exists."));

        // 1. Create the User
        var user = new User
        {
            Username = dto.Username,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            Firstname = dto.Firstname,
            Lastname = dto.Lastname,
            Email = dto.Email,
            UserRole = UserRoles.Student.ToString(),
            DateCreated = DateTime.UtcNow,
            IsActive = true
        };
        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        // 2. Create the Student linked to that User
        var student = _mapper.Map<Student>(dto);
        student.UserID = user.UserID;
        _context.Students.Add(student);
        await _context.SaveChangesAsync();

        var created = await _context.Students
            .Include(s => s.User)
            .Include(s => s.Grade).ThenInclude(g => g.ClassTeacherStaff).ThenInclude(ct => ct.User)
            .FirstAsync(s => s.StudentID == student.StudentID);

        return CreatedAtAction(nameof(GetById),
            new { id = created.StudentID },
            ApiResponse<StudentDto>.Ok(_mapper.Map<StudentDto>(created), "Student created."));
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
        student.User.UpdatedAt = DateTime.UtcNow;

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