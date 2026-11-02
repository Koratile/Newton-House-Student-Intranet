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
                // ✅ FIXED: StudentNumber is a computed column in DB — map directly
                StudentNumber = s.StudentNumber,
                UserID = s.UserID,
                Fullname = s.User.FullName,
                Email = s.User.Email,
                IDNumber = s.IDNumber,
                DOB = s.DOB,
                Gender = s.Gender,
                Ethnicity = s.Ethnicity,
                HomeLanguage = s.HomeLanguage,
                EnrolmentDate = s.EnrolmentDate,
                ClassID = s.ClassID,
                ClassSymbol = s.Class.ClassSymbol,
                GradeID = s.Class.GradeID,
                GradeLevel = s.Class.Grade.GradeLevel,
                ClassTeacher = s.Class.ClassTeacherStaff != null ? s.Class.ClassTeacherStaff.User.FullName : null,
                MedicalAlert = s.MedicalAlert,
                EmergencyName = s.EmergencyName,
                EmergencyPhone = s.EmergencyPhone,
                IsActive = s.IsActive,
                WellnessFlag = s.WellnessFlag,
                Addresses = s.StudentAddresses.Select(sa => new StudentAddressDto
                {
                    AddressID = sa.Address.AddressID,
                    ParentID = sa.Address.ParentID,
                    AddressType = sa.Address.AddressType,
                    Line1 = sa.Address.Line1,
                    Line2 = sa.Address.Line2,
                    Suburb = sa.Address.Suburb,
                    City = sa.Address.City,
                    Province = sa.Address.Province,
                    PostalCode = sa.Address.PostalCode,
                    Country = sa.Address.Country,
                    IsPrimary = sa.IsPrimary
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
                StudentNumber = s.StudentNumber,
                UserID = s.UserID,
                Fullname = s.User.FullName,
                Email = s.User.Email,
                IDNumber = s.IDNumber,
                DOB = s.DOB,
                Gender = s.Gender,
                Ethnicity = s.Ethnicity,
                HomeLanguage = s.HomeLanguage,
                EnrolmentDate = s.EnrolmentDate,
                ClassID = s.ClassID,
                ClassSymbol = s.Class.ClassSymbol,
                GradeID = s.Class.GradeID,
                GradeLevel = s.Class.Grade.GradeLevel,
                ClassTeacher = s.Class.ClassTeacherStaff != null ? s.Class.ClassTeacherStaff.User.FullName : null,
                MedicalAlert = s.MedicalAlert,
                EmergencyName = s.EmergencyName,
                EmergencyPhone = s.EmergencyPhone,
                IsActive = s.IsActive,
                WellnessFlag = s.WellnessFlag,
                Addresses = s.StudentAddresses.Select(sa => new StudentAddressDto
                {
                    AddressID = sa.Address.AddressID,
                    ParentID = sa.Address.ParentID,
                    AddressType = sa.Address.AddressType,
                    Line1 = sa.Address.Line1,
                    Line2 = sa.Address.Line2,
                    Suburb = sa.Address.Suburb,
                    City = sa.Address.City,
                    Province = sa.Address.Province,
                    PostalCode = sa.Address.PostalCode,
                    Country = sa.Address.Country,
                    IsPrimary = sa.IsPrimary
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
                UserID = s.UserID,
                Firstname = s.User.Firstname,
                Lastname = s.User.Lastname,
                Fullname = s.User.FullName,
                Email = s.User.Email,
                UserRole = s.User.UserRole,
                ContactNumber = s.ContactNumber,
                CreatedAt = s.CreatedAt,
                IsActive = s.IsActive
            })
            .ToListAsync();
        return Ok(ApiResponse<IEnumerable<StaffDto>>.Ok(staff));
    }

    [HttpGet("staff/by-user/{userId:int}")]
    public async Task<ActionResult<ApiResponse<int?>>> GetStaffIdByUserId(int userId)
    {
        var staffId = await _context.Staff.Where(s => s.UserID == userId).Select(s => (int?)s.StaffID).FirstOrDefaultAsync();
        return Ok(ApiResponse<int?>.Ok(staffId));
    }

    [HttpGet("students/by-number/{studentNumber}/parent")]
    public async Task<ActionResult<ApiResponse<object>>> GetParentByStudentNumber(string studentNumber)
    {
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
                Firstname = p.User.Firstname,
                Lastname = p.User.Lastname,
                Fullname = p.User.FullName,
                Email = p.User.Email,
                Relationship = p.Relationship,
                ContactNumber = p.ContactNumber,
                IDNumber = p.IDNumber,
                Gender = p.Gender,
                Ethnicity = p.Ethnicity,
                HomeLanguage = p.HomeLanguage,
                ChildCount = p.Students.Count,
                IsActive = p.IsActive,
                StudentIDs = p.Students.Select(s => s.StudentID).ToList(),
                Addresses = _context.ParentAddresses
                    .Where(pa => pa.ParentID == p.ParentID)
                    .Select(pa => new ParentAddressDto
                    {
                        AddressID = pa.AddressID,
                        ParentID = pa.ParentID,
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
            .Where(s => s.User.UserRole == UserRoles.Teacher || s.User.UserRole == UserRoles.HeadOfDepartment)
            .Select(s => new TeacherContactDto
            {
                StaffID = s.StaffID,
                Fullname = s.User.FullName,
                UserRole = s.User.UserRole,
                Email = s.User.Email,
                ContactNumber = s.ContactNumber,
                // ✅ FIXED: Grade.ClassTeacherStaffID doesn't exist — use Classes nav
                ClassTeacherOf = _context.Classes
                    .Where(c => c.ClassTeacherStaffID == s.StaffID)
                    .Select(c => c.Grade.GradeLevel + " " + c.ClassSymbol)
                    .ToList(),
                SubjectsTaught = _context.StaffSubjects
                    .Where(ss => ss.StaffID == s.StaffID)
                    .Select(ss => ss.Subject.Description)
                    .Distinct()
                    .ToList()
            }).OrderBy(s => s.Fullname).ToListAsync();
        return Ok(ApiResponse<IEnumerable<TeacherContactDto>>.Ok(teachers));
    }
}