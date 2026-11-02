#nullable disable
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NewtonHouse.Core.Data;
using NewtonHouse.Core.Dtos.Academic;
using NewtonHouse.Core.Dtos.Common;
using NewtonHouse.Core.Models;

namespace NewtonHouse.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class WellnessController(DBContext context) : ControllerBase
{
    private readonly DBContext _context = context;

    [HttpGet("student/{studentId:int}/support")]
    public async Task<ActionResult<ApiResponse<IEnumerable<LearningSupportUpdateDto>>>> GetSupport(int studentId)
    {
        var notes = await _context.SupportNotes.AsNoTracking()
            .Where(n => n.StudentID == studentId)
            .Where(n => n.Visibility != SupportNoteVisibilities.Private
                     || User.IsInRole(UserRoles.Admin)
                     || User.IsInRole(UserRoles.HeadOfDepartment))
            .OrderByDescending(n => n.CreatedAt)
            .Select(n => new LearningSupportUpdateDto
            {
                UpdateID = n.NoteID,
                StudentID = n.StudentID,
                Title = n.Category ?? "Support Note",        // ✅ FIXED: category is a string
                CategoryID = 0,
                CategoryName = n.Category ?? "Support Note",
                Update = n.Note,
                NextSteps = null,
                SupportStaff = n.Staff != null && n.Staff.User != null ? n.Staff.User.FullName : null,
                DatePosted = n.CreatedAt
            })
            .ToListAsync();
        return Ok(ApiResponse<IEnumerable<LearningSupportUpdateDto>>.Ok(notes));
    }

    [HttpPost("student/{studentId:int}/support")]
    [Authorize(Roles = "Admin,HeadOfDepartment,Teacher")]
    public async Task<ActionResult<ApiResponse<object>>> AddSupportNote(int studentId, [FromBody] CreateLearningSupportUpdateDto dto)
    {
        var userIdStr = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        int.TryParse(userIdStr, out var userId);
        var staffId = await _context.Staff.Where(s => s.UserID == userId).Select(s => (int?)s.StaffID).FirstOrDefaultAsync();
        if (staffId == null) return Forbid();

        // ✅ FIXED: SupportNote.Category is a string, not a byte FK
        _context.SupportNotes.Add(new SupportNote
        {
            StudentID = studentId,
            StaffID = staffId.Value,
            Category = dto.CategoryName ?? "General",
            Note = dto.Update,
            Visibility = string.IsNullOrWhiteSpace(dto.Visibility) ? "Staff" : dto.Visibility,
            CreatedAt = DateTime.UtcNow
        });
        await _context.SaveChangesAsync();
        return Ok(ApiResponse<object>.Ok(null, "Support note added."));
    }

    [HttpGet("incidents/open")]
    [Authorize(Roles = "Admin,HeadOfDepartment")]
    public async Task<ActionResult<ApiResponse<object>>> GetOpenIncidents()
    {
        // ✅ FIXED: Incident has no Category nav — removed i.N.DisplayName
        var incidents = await _context.Incidents.AsNoTracking()
            .Where(i => i.Status != "Resolved")
            .OrderByDescending(i => i.OccurredAt)
            .Select(i => new
            {
                i.IncidentID,
                StudentName = i.Student.User.FullName,
                i.Description,
                i.Severity,
                i.OccurredAt,
                i.Status
            }).ToListAsync();
        return Ok(ApiResponse<object>.Ok(incidents));
    }

    [HttpPost("incidents")]
    [Authorize(Roles = "Admin,HeadOfDepartment,Teacher")]
    public async Task<ActionResult<ApiResponse<object>>> CreateIncident([FromBody] CreateIncidentDto dto)
    {
        var userIdStr = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        int.TryParse(userIdStr, out var userId);
        var staffId = await _context.Staff.Where(s => s.UserID == userId).Select(s => (int?)s.StaffID).FirstOrDefaultAsync();

        // ✅ FIXED: Incident has no CategoryID column; add IncidentID nowhere; use "Open"
        _context.Incidents.Add(new Incident
        {
            StudentID = dto.StudentID,
            StaffID = staffId,
            Description = dto.Description,
            Severity = dto.Severity,
            OccurredAt = dto.OccurredAt,
            Status = "Open"
        });
        await _context.SaveChangesAsync();
        return Ok(ApiResponse<object>.Ok(null, "Incident reported."));
    }

    [HttpPost("incidents/{id:int}/resolve")]
    [Authorize(Roles = "Admin,HeadOfDepartment")]
    public async Task<ActionResult<ApiResponse<object>>> ResolveIncident(int id, [FromBody] string resolution)
    {
        var incident = await _context.Incidents.FindAsync(id);
        if (incident == null) return NotFound(ApiResponse<object>.NotFound("Incident not found."));

        // ✅ FIXED: Incident has no Resolution column — append to Description, mark Resolved
        incident.Status = "Resolved";
        if (!string.IsNullOrWhiteSpace(resolution))
        {
            incident.Description = (incident.Description ?? "") + "\n\n[Resolution] " + resolution;
        }
        await _context.SaveChangesAsync();
        return Ok(ApiResponse<object>.Ok(null, "Incident resolved."));
    }
}