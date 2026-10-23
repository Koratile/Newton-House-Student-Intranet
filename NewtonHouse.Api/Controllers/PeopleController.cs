#nullable disable
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NewtonHouse.Core.Data;
using NewtonHouse.Core.Dtos.Common;
using NewtonHouse.Core.Dtos.Parent;
using NewtonHouse.Core.Dtos.Staff;
using NewtonHouse.Core.Dtos.Student;
using NewtonHouse.Core.Models;

namespace NewtonHouse.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PeopleController(DBContext context, IMapper mapper) : ControllerBase
{
    private readonly DBContext _context = context;
    private readonly IMapper _mapper = mapper;

    [HttpGet("students")]
    public async Task<ActionResult<ApiResponse<IEnumerable<StudentDto>>>> GetStudents()
    {
        var students = await _context.Students.AsNoTracking()
            .Select(s => new StudentDto
            {
                StudentID = s.StudentID,
                UserID = s.UserID,
                Fullname = s.User.FullName,
                DOB = s.DOB,
                EnrolmentDate = s.EnrolmentDate,
                GradeID = s.GradeID,
                GradeLevel = s.Grade.GradeLevel,
                ClassSymbol = s.Grade.ClassSymbol,
                ClassTeacher = s.Grade.ClassTeacherStaff != null ? s.Grade.ClassTeacherStaff.User.FullName : null
            }).ToListAsync();
        return Ok(ApiResponse<IEnumerable<StudentDto>>.Ok(students));
    }

    [HttpGet("students/{id:int}")]
    public async Task<ActionResult<ApiResponse<StudentDto>>> GetStudent(int id)
    {
        var student = await _context.Students.AsNoTracking().Where(s => s.StudentID == id)
            .Select(s => new StudentDto
            {
                StudentID = s.StudentID,
                UserID = s.UserID,
                Fullname = s.User.FullName,
                DOB = s.DOB,
                EnrolmentDate = s.EnrolmentDate,
                GradeID = s.GradeID,
                GradeLevel = s.Grade.GradeLevel,
                ClassSymbol = s.Grade.ClassSymbol,
                ClassTeacher = s.Grade.ClassTeacherStaff != null ? s.Grade.ClassTeacherStaff.User.FullName : null
            }).FirstOrDefaultAsync();
        if (student == null) return NotFound(ApiResponse<StudentDto>.NotFound($"Student {id} not found."));
        return Ok(ApiResponse<StudentDto>.Ok(student));
    }

    [HttpGet("students/by-user/{userId:int}")]
    public async Task<ActionResult<ApiResponse<int?>>> GetStudentIdByUserId(int userId)
    {
        var studentId = await _context.Students.Where(s => s.UserID == userId).Select(s => (int?)s.StudentID).FirstOrDefaultAsync();
        return Ok(ApiResponse<int?>.Ok(studentId));
    }

    [HttpGet("students/by-parent-user/{userId:int}")]
    public async Task<ActionResult<ApiResponse<int?>>> GetFirstChildIdByParentUserId(int userId)
    {
        var studentId = await _context.Students.Where(s => s.Parents.Any(p => p.UserID == userId)).Select(s => (int?)s.StudentID).FirstOrDefaultAsync();
        return Ok(ApiResponse<int?>.Ok(studentId));
    }

    [HttpGet("staff")]
    public async Task<ActionResult<ApiResponse<IEnumerable<StaffDto>>>> GetStaff()
    {
        var staff = await _context.Staff.AsNoTracking()
            .Select(s => new StaffDto { StaffID = s.StaffID, Fullname = s.User.FullName, Email = s.User.Email, JobRole = s.JobRole, ContactNumber = s.ContactNumber })
            .ToListAsync();
        return Ok(ApiResponse<IEnumerable<StaffDto>>.Ok(staff));
    }

    [HttpGet("parents")]
    public async Task<ActionResult<ApiResponse<IEnumerable<ParentDto>>>> GetParents()
    {
        var parents = await _context.Parents.AsNoTracking()
            .Select(p => new ParentDto { ParentID = p.ParentID, Fullname = p.User.FullName, Email = p.User.Email, Relationship = p.Relationship, ContactNumber = p.ContactNumber })
            .ToListAsync();
        return Ok(ApiResponse<IEnumerable<ParentDto>>.Ok(parents));
    }

    [HttpGet("contacts")]
    public async Task<ActionResult<ApiResponse<IEnumerable<TeacherContactDto>>>> GetContacts()
    {
        var teachers = await _context.Staff.AsNoTracking()
            .Where(s => s.JobRole == StaffMembers.Teacher || s.JobRole == StaffMembers.HeadOfDepartment)
            .Select(s => new TeacherContactDto
            {
                StaffID = s.StaffID,
                Fullname = s.User.FullName,
                JobRole = s.JobRole,
                Email = s.User.Email,
                ContactNumber = s.ContactNumber,
                ClassTeacherOf = _context.Grades.Where(g => g.ClassTeacherStaffID == s.StaffID).Select(g => g.GradeLevel + " " + g.ClassSymbol).ToList(),
                SubjectsTaught = _context.StaffSubjects.Where(ss => ss.StaffID == s.StaffID).Select(ss => ss.Subject.Description).Distinct().ToList()
            }).OrderBy(s => s.Fullname).ToListAsync();
        return Ok(ApiResponse<IEnumerable<TeacherContactDto>>.Ok(teachers));
    }
}