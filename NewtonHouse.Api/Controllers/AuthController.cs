#nullable disable
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NewtonHouse.Core.Data;
using NewtonHouse.Core.Dtos.Common;
using NewtonHouse.Core.Models;
using NewtonHouse.Core.Security;

namespace NewtonHouse.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(DBContext context, IPasswordHasher<AppUser> hasher) : ControllerBase
{
    private readonly DBContext _context = context;
    private readonly IPasswordHasher<AppUser> _hasher = hasher;

    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<ActionResult<ApiResponse<object>>> Register([FromBody] RegisterDto dto)
    {
        if (await _context.AppUsers.AnyAsync(u => u.Username == dto.Username))
            return BadRequest(ApiResponse<object>.Fail("Username already exists."));

        var user = new AppUser
        {
            Username = dto.Username,
            Firstname = dto.Firstname,
            Lastname = dto.Lastname,
            Email = dto.Email,
            UserRole = UserRoles.Parent, // Default
            IsActive = true,
            DateCreated = DateTime.UtcNow
        };
        user.PasswordHash = _hasher.HashPassword(user, dto.Password);

        _context.AppUsers.Add(user);
        await _context.SaveChangesAsync();

        return Ok(ApiResponse<object>.Ok(null, "User registered successfully."));
    }
}

public class RegisterDto
{
    public string Username { get; set; }
    public string Password { get; set; }
    public string Firstname { get; set; }
    public string Lastname { get; set; }
    public string Email { get; set; }
}