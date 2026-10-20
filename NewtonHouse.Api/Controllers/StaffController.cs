#nullable disable
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NewtonHouse.Core.Data;
using NewtonHouse.Core.Dtos.Staff;
using NewtonHouse.Core.Dtos.Common;
using NewtonHouse.Core.Models;

namespace NewtonHouse.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class StaffController : ControllerBase
{
    private readonly DBContext _context;
    private readonly IMapper _mapper;

    public StaffController(DBContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<IEnumerable<StaffDto>>>> GetAll()
    {
        var staff = await _context.Staff
            .AsNoTracking()
            .Include(s => s.User)
            .ToListAsync();

        return Ok(ApiResponse<IEnumerable<StaffDto>>.Ok(_mapper.Map<List<StaffDto>>(staff)));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ApiResponse<StaffDto>>> GetById(int id)
    {
        var staff = await _context.Staff
            .AsNoTracking()
            .Include(s => s.User)
            .FirstOrDefaultAsync(s => s.StaffID == id);

        if (staff == null)
            return NotFound(ApiResponse<StaffDto>.NotFound($"Staff {id} not found."));

        return Ok(ApiResponse<StaffDto>.Ok(_mapper.Map<StaffDto>(staff)));
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse<StaffDto>>> Create([FromBody] CreateStaffDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        if (!StaffMembers.All.Contains(dto.JobRole, StringComparer.OrdinalIgnoreCase))
            return BadRequest(ApiResponse<StaffDto>.Fail("Invalid job role."));

        if (await _context.AppUsers.AnyAsync(u => u.Username == dto.Username))
            return BadRequest(ApiResponse<StaffDto>.Fail("Username already exists."));

        if (await _context.AppUsers.AnyAsync(u => u.Email == dto.Email))
            return BadRequest(ApiResponse<StaffDto>.Fail("Email already exists."));

        var user = new AppUser
        {
            Username = dto.Username,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            Firstname = dto.Firstname,
            Lastname = dto.Lastname,
            Email = dto.Email,
            UserRole = MapJobRoleToUserRole(dto.JobRole),
            DateCreated = DateTime.UtcNow,
            IsActive = true
        };
        _context.AppUsers.Add(user);
        await _context.SaveChangesAsync();

        var staff = _mapper.Map<Staff>(dto);
        staff.UserID = user.UserID;
        _context.Staff.Add(staff);
        await _context.SaveChangesAsync();

        var created = await _context.Staff.Include(s => s.User)
            .FirstAsync(s => s.StaffID == staff.StaffID);

        return CreatedAtAction(nameof(GetById),
            new { id = created.StaffID },
            ApiResponse<StaffDto>.Ok(_mapper.Map<StaffDto>(created), "Staff created."));
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse<StaffDto>>> Update(int id, [FromBody] UpdateStaffDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        if (id != dto.StaffID) return BadRequest(ApiResponse<StaffDto>.Fail("ID mismatch."));

        if (!StaffMembers.All.Contains(dto.JobRole, StringComparer.OrdinalIgnoreCase))
            return BadRequest(ApiResponse<StaffDto>.Fail("Invalid job role."));

        var staff = await _context.Staff.Include(s => s.User)
            .FirstOrDefaultAsync(s => s.StaffID == id);

        if (staff == null)
            return NotFound(ApiResponse<StaffDto>.NotFound($"Staff {id} not found."));

        staff.User.Firstname = dto.Firstname;
        staff.User.Lastname = dto.Lastname;
        staff.User.Email = dto.Email;
        staff.User.ModifiedAt = DateTime.UtcNow;
        staff.User.UserRole = MapJobRoleToUserRole(dto.JobRole);
        staff.ContactNumber = dto.ContactNumber;
        staff.JobRole = dto.JobRole;

        await _context.SaveChangesAsync();

        var updated = await _context.Staff.Include(s => s.User)
            .FirstAsync(s => s.StaffID == id);

        return Ok(ApiResponse<StaffDto>.Ok(_mapper.Map<StaffDto>(updated), "Staff updated."));
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse<object>>> Delete(int id)
    {
        var staff = await _context.Staff.FindAsync(id);
        if (staff == null)
            return NotFound(ApiResponse<object>.NotFound($"Staff {id} not found."));

        _context.Staff.Remove(staff);
        await _context.SaveChangesAsync();
        return Ok(ApiResponse<object>.Ok(null, "Staff deleted."));
    }

    // Returns the UserRole (string) for a given job role.
    private static string MapJobRoleToUserRole(string jobRole) => jobRole switch
    {
        StaffMembers.Teacher => UserRoles.Teacher,
        StaffMembers.HeadOfDepartment => UserRoles.HeadOfDepartment,
        StaffMembers.Principal => UserRoles.Admin,
        StaffMembers.VicePrincipal => UserRoles.Admin,
        StaffMembers.Administrator => UserRoles.Admin,
        _ => UserRoles.Teacher   // Support → default
    };

    [HttpGet("contacts")]
    [AllowAnonymous]
    public async Task<ActionResult<ApiResponse<IEnumerable<TeacherContactDto>>>> GetTeacherContacts()
    {
        var teachers = await _context.Staff
            .AsNoTracking()
            .Where(s => s.JobRole == StaffMembers.Teacher
                     || s.JobRole == StaffMembers.HeadOfDepartment)
            .Select(s => new TeacherContactDto
            {
                StaffID = s.StaffID,
                Fullname = s.User.FullName,
                JobRole = s.JobRole,
                Email = s.User.Email,
                ContactNumber = s.ContactNumber,
                ClassTeacherOf = _context.Grades
                    .Where(g => g.ClassTeacherStaffID == s.StaffID)
                    .Select(g => g.GradeLevel + " " + g.ClassSymbol)
                    .ToList(),
                SubjectsTaught = _context.StaffSubjects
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