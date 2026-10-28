#nullable disable
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NewtonHouse.Core.Data;
using NewtonHouse.Core.Dtos.Common;
using NewtonHouse.Core.Models;
using NewtonHouse.Core.Security;
using System.ComponentModel.DataAnnotations;

namespace NewtonHouse.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(
    DBContext context,
    IPasswordHasher<AppUser> hasher,
    ILogger<AuthController> logger) : ControllerBase
{
    private readonly DBContext _context = context;
    private readonly IPasswordHasher<AppUser> _hasher = hasher;
    private readonly ILogger<AuthController> _logger = logger;

    // ------------------------------------------------------------
    // POST /api/auth/register/parent
    // Self-registration — creates an AppUser + Parent profile.
    // Other roles (Teacher, Student, HOD) are created by Admin only.
    // ------------------------------------------------------------
    [HttpPost("register/parent")]
    [AllowAnonymous]
    public async Task<ActionResult<ApiResponse<object>>> RegisterParent([FromBody] RegisterParentDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        if (await _context.AppUsers.AnyAsync(u => u.Username == dto.Username))
            return BadRequest(ApiResponse<object>.Fail("Username already exists."));

        if (await _context.AppUsers.AnyAsync(u => u.Email == dto.Email))
            return BadRequest(ApiResponse<object>.Fail("Email already registered."));

        if (!string.IsNullOrWhiteSpace(dto.IDNumber)
            && await _context.Parents.AnyAsync(p => p.IDNumber == dto.IDNumber))
            return BadRequest(ApiResponse<object>.Fail("A parent with this SA ID number already exists."));

        await using var tx = await _context.Database.BeginTransactionAsync();
        try
        {
            var user = new AppUser
            {
                Username = dto.Username.Trim(),
                Firstname = dto.Firstname.Trim(),
                Lastname = dto.Lastname.Trim(),
                Email = dto.Email.Trim(),
                UserRole = UserRoles.Parent,
                IsActive = true,
                DateCreated = DateTime.UtcNow
            };
            user.PasswordHash = _hasher.HashPassword(user, dto.Password);

            _context.AppUsers.Add(user);
            await _context.SaveChangesAsync();   // get UserID

            var parent = new Parent
            {
                UserID = user.UserID,
                Relationship = dto.Relationship,
                ContactNumber = dto.ContactNumber?.Trim(),
                CreatedAt = DateTime.UtcNow,
                IsActive = true,
                IDNumber = dto.IDNumber?.Trim(),
                Gender = dto.Gender?.Trim(),
                Ethnicity = dto.Ethnicity?.Trim(),
                HomeLanguage = dto.HomeLanguage?.Trim()
            };
            _context.Parents.Add(parent);
            await _context.SaveChangesAsync();

            await tx.CommitAsync();

            return Ok(ApiResponse<object>.Ok(null, "Parent account registered successfully."));
        }
        catch (Exception ex)
        {
            await tx.RollbackAsync();
            _logger.LogError(ex, "Unexpected error registering parent {Username}", dto.Username);
            return StatusCode(500, ApiResponse<object>.Fail("An error occurred. Please try again."));
        }
    }
}

public class RegisterParentDto
{
    [Required, StringLength(100, MinimumLength = 3)]
    public string Username { get; set; }

    [Required, StringLength(100, MinimumLength = 8)]
    [DataType(DataType.Password)]
    public string Password { get; set; }

    [Required, StringLength(100, MinimumLength = 2)]
    public string Firstname { get; set; }

    [Required, StringLength(100, MinimumLength = 2)]
    public string Lastname { get; set; }

    [Required, EmailAddress, StringLength(150)]
    public string Email { get; set; }

    [Required, StringLength(20)]
    public string Relationship { get; set; }   // Mother, Father, Guardian, Other

    [StringLength(20)]
    public string ContactNumber { get; set; }

    // Optional demographics (match Parent columns)
    [StringLength(13, MinimumLength = 13)]
    [RegularExpression(@"^\d{13}$", ErrorMessage = "SA ID must be exactly 13 digits.")]
    public string IDNumber { get; set; }

    [StringLength(30)]
    public string Gender { get; set; }

    [StringLength(60)]
    public string Ethnicity { get; set; }

    [StringLength(60)]
    public string HomeLanguage { get; set; }
}