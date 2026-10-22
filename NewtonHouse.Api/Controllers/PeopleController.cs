#nullable disable
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NewtonHouse.Core.Data;
using NewtonHouse.Core.Dtos.Common;
using NewtonHouse.Core.Dtos.Student;
using NewtonHouse.Core.Dtos.Parent;
using NewtonHouse.Core.Dtos.Staff;

namespace NewtonHouse.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PeopleController(DBContext context, IMapper mapper) : ControllerBase
{
    private readonly DBContext _context = context;
    private readonly IMapper _mapper = mapper;

    // ==========================================
    // STUDENTS
    // ==========================================
    [HttpGet("students")]
    public async Task<ActionResult<ApiResponse<IEnumerable<StudentDto>>>> GetStudents()
    {
        var students = await _context.Students
            .AsNoTracking()
            .Select(s => new StudentDto
            {
                StudentID = s.StudentID,
                Fullname = s.User.FullName,
                // Add other needed fields
            }).ToListAsync();

        return Ok(ApiResponse<IEnumerable<StudentDto>>.Ok(students));
    }

    [HttpGet("students/{id:int}")]
    public async Task<ActionResult<ApiResponse<StudentDto>>> GetStudent(int id)
    {
        // ...
        return Ok(ApiResponse<StudentDto>.Ok(null));
    }

    // ==========================================
    // STAFF
    // ==========================================
    [HttpGet("staff")]
    public async Task<ActionResult<ApiResponse<IEnumerable<StaffDto>>>> GetStaff()
    {
        // ...
        return Ok(ApiResponse<IEnumerable<StaffDto>>.Ok(null));
    }

    // ==========================================
    // PARENTS
    // ==========================================
    [HttpGet("parents")]
    public async Task<ActionResult<ApiResponse<IEnumerable<ParentDto>>>> GetParents()
    {
        // ...
        return Ok(ApiResponse<IEnumerable<ParentDto>>.Ok(null));
    }

    // ==========================================
    // CONTACTS DIRECTORY
    // ==========================================
    [HttpGet("contacts")]
    public async Task<ActionResult<ApiResponse<IEnumerable<TeacherContactDto>>>> GetContacts()
    {
        // ...
        return Ok(ApiResponse<IEnumerable<TeacherContactDto>>.Ok(null));
    }
}