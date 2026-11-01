#nullable disable
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NewtonHouse.Core.Data;
using NewtonHouse.Core.Dtos.Common;
using NewtonHouse.Core.Dtos.People;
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
                StudentNumber = $"ST{s.DOB:yyMMdd}{s.StudentID:D4}",
                UserID = s.UserID,
                Fullname = s.User.FullName,
                IDNumber = s.IDNumber,
                DOB = s.DOB,
                Gender = s.Gender,
                Ethnicity = s.Ethnicity,
                HomeLanguage = s.HomeLanguage,
                EnrolmentDate = s.EnrolmentDate,
                GradeID = s.GradeID,
                GradeLevel = s.Grade.GradeLevel,
                ClassSymbol = s.Grade.ClassSymbol,
                ClassTeacher = s.Grade.ClassTeacherStaff != null ? s.Grade.ClassTeacherStaff.User.FullName : null,
                MedicalAlert = s.MedicalAlert,
                EmergencyName = s.EmergencyName,
                EmergencyPhone = s.EmergencyPhone,
                Addresses = s.Addresses.Select(a => new StudentAddressDto
                {
                    AddressID = a.AddressID,
                    AddressType = a.ParentAddress.AddressType,
                    Line1 = a.ParentAddress.Line1,
                    Line2 = a.ParentAddress.Line2,
                    Suburb = a.ParentAddress.Suburb,
                    City = a.ParentAddress.City,
                    Province = a.ParentAddress.Province,
                    PostalCode = a.ParentAddress.PostalCode,
                    Country = a.ParentAddress.Country,
                    IsPrimary = a.IsPrimary
                }).ToList()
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
                StudentNumber = $"ST{s.DOB:yyMMdd}{s.StudentID:D4}",
                UserID = s.UserID,
                Fullname = s.User.FullName,
                IDNumber = s.IDNumber,
                DOB = s.DOB,
                Gender = s.Gender,
                Ethnicity = s.Ethnicity,
                HomeLanguage = s.HomeLanguage,
                EnrolmentDate = s.EnrolmentDate,
                GradeID = s.GradeID,
                GradeLevel = s.Grade.GradeLevel,
                ClassSymbol = s.Grade.ClassSymbol,
                ClassTeacher = s.Grade.ClassTeacherStaff != null ? s.Grade.ClassTeacherStaff.User.FullName : null,
                MedicalAlert = s.MedicalAlert,
                EmergencyName = s.EmergencyName,
                EmergencyPhone = s.EmergencyPhone,
                Addresses = s.Addresses.Select(a => new StudentAddressDto
                {
                    AddressID = a.AddressID,
                    AddressType = a.ParentAddress.AddressType,
                    Line1 = a.ParentAddress.Line1,
                    Line2 = a.ParentAddress.Line2,
                    Suburb = a.ParentAddress.Suburb,
                    City = a.ParentAddress.City,
                    Province = a.ParentAddress.Province,
                    PostalCode = a.ParentAddress.PostalCode,
                    Country = a.ParentAddress.Country,
                    IsPrimary = a.IsPrimary
                }).ToList()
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
            .Select(s => new StaffDto
            {
                StaffID = s.StaffID,
                Fullname = s.User.FullName,
                Email = s.User.Email,
                UserRole = s.User.UserRole, // <-- Changed from s.JobRole
                ContactNumber = s.ContactNumber
            })
            .ToListAsync();
        return Ok(ApiResponse<IEnumerable<StaffDto>>.Ok(staff));
    }

    [HttpGet("students/by-number/{studentNumber}/parent")]
    public async Task<ActionResult<ApiResponse<object>>> GetParentByStudentNumber(string studentNumber)
    {
        // Note: Since StudentNum is computed in C# now, you can't search by it in SQL directly.
        // You must parse the StudentID from the string "ST00042" -> 42
        int parsedId = 0;
        if (studentNumber.StartsWith("ST") && int.TryParse(studentNumber.Substring(2), out var id))
        {
            parsedId = id;
        }
        else if (int.TryParse(studentNumber, out var rawId))
        {
            parsedId = rawId;
        }

        var student = await _context.Students
            .Include(s => s.Parents).ThenInclude(p => p.User)
            .FirstOrDefaultAsync(s => s.StudentID == parsedId || s.User.Username == studentNumber);

        if (student == null)
            return NotFound(ApiResponse<object>.NotFound($"Student with number '{studentNumber}' not found."));

        var parent = student.Parents.FirstOrDefault();
        if (parent == null)
            return NotFound(ApiResponse<object>.NotFound("No parent linked to this student."));

        var parentData = new
        {
            parentID = parent.ParentID,
            parentName = parent.User.Firstname,
            parentLast = parent.User.Lastname,
            email = parent.User.Email,
            phone = parent.ContactNumber
        };

        return Ok(ApiResponse<object>.Ok(parentData));
    }

    [HttpGet("parents")]
    public async Task<ActionResult<ApiResponse<IEnumerable<ParentDto>>>> GetParents()
    {
        var parents = await _context.Parents.AsNoTracking()
            .Select(p => new ParentDto
            {
                ParentID = p.ParentID,
                UserID = p.UserID,
                Fullname = p.User.FullName,
                Email = p.User.Email,
                Relationship = p.Relationship,
                ContactNumber = p.ContactNumber,
                ChildCount = p.Students.Count,
                IsActive = p.IsActive,
                Addresses = _context.ParentAddresses
                    .Where(pa => pa.ParentID == p.ParentID)
                    .Select(pa => new ParentAddressDto
                    {
                        AddressID = pa.AddressID,
                        AddressType = pa.AddressType,
                        Line1 = pa.Line1,
                        Line2 = pa.Line2,
                        Suburb = pa.Suburb,
                        City = pa.City,
                        Province = pa.Province,
                        PostalCode = pa.PostalCode,
                        Country = pa.Country,
                        IsPrimary = pa.IsPrimary
                    }).ToList()
            })
            .ToListAsync();
        return Ok(ApiResponse<IEnumerable<ParentDto>>.Ok(parents));
    }

    [HttpGet("contacts")]
    public async Task<ActionResult<ApiResponse<IEnumerable<TeacherContactDto>>>> GetContacts()
    {
        var teachers = await _context.Staff.AsNoTracking()
            .Where(s => s.User.UserRole == UserRoles.Teacher || s.User.UserRole == UserRoles.HeadOfDepartment) // <-- Changed from s.JobRole
            .Select(s => new TeacherContactDto
            {
                StaffID = s.StaffID,
                Fullname = s.User.FullName,
                UserRole = s.User.UserRole, // <-- Changed from s.JobRole
                Email = s.User.Email,
                ContactNumber = s.ContactNumber,
                ClassTeacherOf = _context.Grades.Where(g => g.ClassTeacherStaffID == s.StaffID).Select(g => g.GradeLevel + " " + g.ClassSymbol).ToList(),
                SubjectsTaught = _context.StaffSubjects.Where(ss => ss.StaffID == s.StaffID).Select(ss => ss.Subject.Description).Distinct().ToList()
            }).OrderBy(s => s.Fullname).ToListAsync();
        return Ok(ApiResponse<IEnumerable<TeacherContactDto>>.Ok(teachers));
    }
}