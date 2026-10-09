using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NewtonHouse.Core.Data;
using NewtonHouse.Core.Dtos.Common;
using NewtonHouse.Core.Dtos.Staff;

namespace NewtonHouse.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ContactsController : ControllerBase
{
    private readonly DBContext _context;
    public ContactsController(DBContext context) => _context = context;

    [HttpGet]
    public async Task<ActionResult<ApiResponse<IEnumerable<TeacherContactDto>>>> GetDirectory()
    {
        var teachers = await _context.Staff
            .AsNoTracking()
            .Include(s => s.User)
            .Where(s => s.JobRole == StaffMembers.Teacher
                     || s.JobRole == StaffMembers.HeadOfDepartment
                     || s.JobRole == StaffMembers.Principal
                     || s.JobRole == StaffMembers.VicePrincipal
                     || s.JobRole == StaffMembers.Administrator)
            .Select(s => new TeacherContactDto
            {
                StaffID = s.StaffID,
                Fullname = (s.User.Firstname + " " + s.User.Lastname).Trim(),
                JobRole = s.JobRole,
                Email = s.User.Email,
                ContactNumber = s.ContactNumber,
                ClassTeacherOf = _context.Grades
                    .Where(g => g.ClassTeacherStaffID == s.StaffID)
                    .Select(g => g.GradeLevel.ToString() + " " + g.ClassSymbol.ToString())
                    .ToList(),
                SubjectsTaught = _context.SubjectStaffs
                    .Where(ss => ss.StaffID == s.StaffID)
                    .Select(ss => ss.Subject.Description)
                    .Distinct()
                    .ToList()
            })
            .OrderBy(s => s.Fullname)
            .ToListAsync();

        return Ok(ApiResponse<IEnumerable<TeacherContactDto>>.Ok(teachers));
    }
}