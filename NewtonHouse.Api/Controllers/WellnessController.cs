#nullable disable
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NewtonHouse.Core.Data;
using NewtonHouse.Core.Dtos.Common;
using NewtonHouse.Core.Dtos.Academic;
using NewtonHouse.Core.Models;

namespace NewtonHouse.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class WellnessController : ControllerBase
{
    private readonly DBContext _context;
    public WellnessController(DBContext context) => _context = context;

    [HttpGet("students/{studentId:int}/support-updates")]
    public async Task<ActionResult<ApiResponse<IEnumerable<LearningSupportUpdateDto>>>> GetSupportUpdates(int studentId)
    {
        if (!await _context.Students.AnyAsync(s => s.StudentID == studentId))
            return NotFound(ApiResponse<IEnumerable<LearningSupportUpdateDto>>.NotFound($"Student {studentId} not found."));

        var updates = await _context.SupportNotes
            .AsNoTracking()
            .Where(n => n.StudentID == studentId)
            .Where(n => n.Visibility != SupportNoteVisibilities.Private
                     || User.IsInRole(UserRoles.Admin)
                     || User.IsInRole(UserRoles.HeadOfDepartment))
            .OrderByDescending(n => n.CreatedAt)
            .Select(n => new LearningSupportUpdateDto
            {
                UpdateID = n.SupportNoteID,
                StudentID = n.StudentID,
                Title = n.Category != null ? n.Category.DisplayName : "Support note",
                CategoryID = n.CategoryID ?? 0,
                CategoryName = n.Category != null ? n.Category.DisplayName : null,
                Update = n.NoteText,
                NextSteps = null,                      // no column for this yet — null
                SupportStaff = n.AuthorStaff.User.FullName,
                DatePosted = n.CreatedAt
            })
            .ToListAsync();

        return Ok(ApiResponse<IEnumerable<LearningSupportUpdateDto>>.Ok(updates));
    }
}