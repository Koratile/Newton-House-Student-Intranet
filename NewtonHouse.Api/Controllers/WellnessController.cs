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
public class WellnessController : ControllerBase
{
    private readonly DBContext _context;
    public WellnessController(DBContext context) => _context = context;

    [HttpGet("student/{studentId:int}/support")]
    public async Task<ActionResult<ApiResponse<IEnumerable<LearningSupportUpdateDto>>>> GetSupport(int studentId)
    {
        var notes = await _context.SupportNotes.AsNoTracking().Where(n => n.StudentID == studentId)
            .Where(n => n.Visibility != SupportNoteVisibilities.Private || User.IsInRole(UserRoles.Admin) || User.IsInRole(UserRoles.HeadOfDepartment))
            .OrderByDescending(n => n.CreatedAt)
            .Select(n => new LearningSupportUpdateDto { UpdateID = n.SupportNoteID, StudentID = n.StudentID, Title = n.Category != null ? n.Category.DisplayName : "Support Note", CategoryID = n.CategoryID ?? 0, Update = n.NoteText, SupportStaff = n.AuthorStaff.User.FullName, DatePosted = n.CreatedAt }).ToListAsync();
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

        _context.SupportNotes.Add(new SupportNote { StudentID = studentId, AuthorStaffID = staffId.Value, CategoryID = dto.CategoryID == 0 ? null : dto.CategoryID, NoteText = dto.Update, Visibility = dto.Visibility ?? "Staff", CreatedAt = DateTime.UtcNow });
        await _context.SaveChangesAsync();
        return Ok(ApiResponse<object>.Ok(null, "Support note added."));
    }

    [HttpGet("incidents/open")]
    [Authorize(Roles = "Admin,HeadOfDepartment")]
    public async Task<ActionResult<ApiResponse<object>>> GetOpenIncidents()
    {
        var incidents = await _context.Incidents.AsNoTracking().Where(i => i.Status != IncidentStatuses.Resolved).OrderByDescending(i => i.OccurredAt)
            .Select(i => new { i.IncidentID, StudentName = i.Student.User.FullName, i.Category.DisplayName, i.Description, i.Severity, i.OccurredAt, i.Status }).ToListAsync();
        return Ok(ApiResponse<object>.Ok(incidents));
    }

    [HttpPost("incidents")]
    [Authorize(Roles = "Admin,HeadOfDepartment,Teacher")]
    public async Task<ActionResult<ApiResponse<object>>> CreateIncident([FromBody] CreateIncidentDto dto)
    {
        var userIdStr = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        int.TryParse(userIdStr, out var userId);
        var staffId = await _context.Staff.Where(s => s.UserID == userId).Select(s => (int?)s.StaffID).FirstOrDefaultAsync();

        _context.Incidents.Add(new Incident { StudentID = dto.StudentID, CategoryID = dto.CategoryID, Description = dto.Description, Severity = dto.Severity, ReportedByStaffID = staffId, OccurredAt = dto.OccurredAt, Status = "Open", CreatedAt = DateTime.UtcNow });
        await _context.SaveChangesAsync();
        return Ok(ApiResponse<object>.Ok(null, "Incident reported."));
    }

    [HttpPost("incidents/{id:int}/resolve")]
    [Authorize(Roles = "Admin,HeadOfDepartment")]
    public async Task<ActionResult<ApiResponse<object>>> ResolveIncident(int id, [FromBody] string resolution)
    {
        var incident = await _context.Incidents.FindAsync(id);
        if (incident == null) return NotFound(ApiResponse<object>.NotFound("Incident not found."));
        incident.Status = "Resolved"; incident.Resolution = resolution;
        await _context.SaveChangesAsync();
        return Ok(ApiResponse<object>.Ok(null, "Incident resolved."));
    }
}

public class CreateLearningSupportUpdateDto { public byte CategoryID { get; set; } public string Update { get; set; } public string Visibility { get; set; } = "Staff"; }
public class CreateIncidentDto { public int StudentID { get; set; } public byte CategoryID { get; set; } public string Description { get; set; } public byte Severity { get; set; } public DateTime OccurredAt { get; set; } }