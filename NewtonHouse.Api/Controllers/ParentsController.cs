#nullable disable
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NewtonHouse.Core.Data;
using NewtonHouse.Core.Dtos.Parent;
using NewtonHouse.Core.Dtos.Common;
using NewtonHouse.Core.Models;

namespace NewtonHouse.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ParentsController : ControllerBase
{
    private readonly DBContext _context;
    private readonly IMapper _mapper;

    public ParentsController(DBContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<IEnumerable<ParentDto>>>> GetAll()
    {
        var parents = await _context.Parents
            .AsNoTracking()
            .Include(p => p.User)
            .Include(p => p.Students)
            .ToListAsync();

        return Ok(ApiResponse<IEnumerable<ParentDto>>.Ok(_mapper.Map<List<ParentDto>>(parents)));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ApiResponse<ParentDto>>> GetById(int id)
    {
        var parent = await _context.Parents
            .AsNoTracking()
            .Include(p => p.User)
            .Include(p => p.Students)
            .FirstOrDefaultAsync(p => p.ParentID == id);

        if (parent == null)
            return NotFound(ApiResponse<ParentDto>.NotFound($"Parent {id} not found."));

        return Ok(ApiResponse<ParentDto>.Ok(_mapper.Map<ParentDto>(parent)));
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Teacher")]
    public async Task<ActionResult<ApiResponse<ParentDto>>> Create([FromBody] CreateParentDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        if (await _context.AppUsers.AnyAsync(u => u.Username == dto.Username))
            return BadRequest(ApiResponse<ParentDto>.Fail("Username already exists."));

        if (await _context.AppUsers.AnyAsync(u => u.Email == dto.Email))
            return BadRequest(ApiResponse<ParentDto>.Fail("Email already exists."));

        var user = new AppUser
        {
            Username = dto.Username,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            Firstname = dto.Firstname,
            Lastname = dto.Lastname,
            Email = dto.Email,
            UserRole = UserRoles.Parent,
            DateCreated = DateTime.UtcNow,
            IsActive = true
        };
        _context.AppUsers.Add(user);
        await _context.SaveChangesAsync();

        var parent = _mapper.Map<Parent>(dto);
        parent.UserID = user.UserID;
        _context.Parents.Add(parent);
        await _context.SaveChangesAsync();

        var created = await _context.Parents
            .Include(p => p.User)
            .Include(p => p.Students)
            .FirstAsync(p => p.ParentID == parent.ParentID);

        return CreatedAtAction(nameof(GetById),
            new { id = created.ParentID },
            ApiResponse<ParentDto>.Ok(_mapper.Map<ParentDto>(created), "Parent created."));
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin,Teacher")]
    public async Task<ActionResult<ApiResponse<ParentDto>>> Update(int id, [FromBody] UpdateParentDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        if (id != dto.ParentID) return BadRequest(ApiResponse<ParentDto>.Fail("ID mismatch."));

        var parent = await _context.Parents.Include(p => p.User)
            .FirstOrDefaultAsync(p => p.ParentID == id);

        if (parent == null)
            return NotFound(ApiResponse<ParentDto>.NotFound($"Parent {id} not found."));

        parent.User.Firstname = dto.Firstname;
        parent.User.Lastname = dto.Lastname;
        parent.User.Email = dto.Email;
        parent.User.ModifiedAt = DateTime.UtcNow;

        parent.ContactNumber = dto.ContactNumber;
        parent.Address = dto.Address;
        parent.Relationship = dto.Relationship;

        await _context.SaveChangesAsync();

        var updated = await _context.Parents
            .Include(p => p.User).Include(p => p.Students)
            .FirstAsync(p => p.ParentID == id);

        return Ok(ApiResponse<ParentDto>.Ok(_mapper.Map<ParentDto>(updated), "Parent updated."));
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse<object>>> Delete(int id)
    {
        var parent = await _context.Parents.FindAsync(id);
        if (parent == null)
            return NotFound(ApiResponse<object>.NotFound($"Parent {id} not found."));

        _context.Parents.Remove(parent);
        await _context.SaveChangesAsync();
        return Ok(ApiResponse<object>.Ok(null, "Parent deleted."));
    }
}