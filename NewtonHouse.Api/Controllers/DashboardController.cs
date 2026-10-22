#nullable disable
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NewtonHouse.Core.Data;
using NewtonHouse.Core.Dtos.Common;
using NewtonHouse.Core.Dtos.Dashboard;
using NewtonHouse.Core.Models;

namespace NewtonHouse.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DashboardController(DBContext context) : ControllerBase
{
    private readonly DBContext _context = context;

    [HttpGet("stats")]
    public async Task<ActionResult<ApiResponse<DashboardStatsDto>>> GetStats()
    {
        var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "0");
        var role = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;

        var dto = new DashboardStatsDto { UserRole = role };

        // Optimization: AsNoTracking for the user
        var user = await _context.AppUsers.AsNoTracking().FirstOrDefaultAsync(u => u.UserID == userId);
        dto.FullName = user?.FullName ?? "User";

        if (role == UserRoles.Admin)
        {
            // We can run these counts concurrently using Task.WhenAll if needed, 
            // but EF Core context is not thread-safe, so we keep them sequential but AsNoTracking.
            dto.TotalUsers = await _context.AppUsers.AsNoTracking().CountAsync();
            dto.Students = await _context.AppUsers.AsNoTracking().CountAsync(u => u.UserRole == UserRoles.Student);
            dto.Parents = await _context.AppUsers.AsNoTracking().CountAsync(u => u.UserRole == UserRoles.Parent);
            dto.PendingApprovals = await _context.AppUsers.AsNoTracking().CountAsync(u => !u.IsActive);

            dto.Staff.Teachers = await _context.Staff.AsNoTracking().CountAsync(s => s.JobRole == StaffMembers.Teacher);
            dto.Staff.Support = await _context.Staff.AsNoTracking().CountAsync(s => s.JobRole == StaffMembers.Administrator);
            dto.Staff.Leadership = await _context.Staff.AsNoTracking().CountAsync(s => s.JobRole == StaffMembers.HeadOfDepartment);
        }
        else if (role == UserRoles.Teacher)
        {
            var staff = await _context.Staff.AsNoTracking().FirstOrDefaultAsync(s => s.UserID == userId);
            if (staff != null)
            {
                dto.PendingMarking = await _context.Assessments
                    .AsNoTracking()
                    .CountAsync(a => a.CreatedByStaffID == staff.StaffID && !a.AssessmentResults.Any());

                dto.ClassesToday = await _context.StaffSubjects
                    .AsNoTracking()
                    .CountAsync(ss => ss.StaffID == staff.StaffID);
            }
        }
        else if (role == UserRoles.Student || role == UserRoles.Parent)
        {
            // Combined logic for Student and Parent to eliminate duplicate code
            var studentId = role == UserRoles.Student
                ? await _context.Students.AsNoTracking().Where(s => s.UserID == userId).Select(s => s.StudentID).FirstOrDefaultAsync()
                : await _context.Students.AsNoTracking().Where(s => s.Parents.Any(p => p.User.UserID == userId)).Select(s => s.StudentID).FirstOrDefaultAsync();

            if (studentId != 0)
            {
                var student = await _context.Students
                    .AsNoTracking()
                    .Where(s => s.StudentID == studentId)
                    .Select(s => new { s.StudentID, s.GradeID })
                    .FirstOrDefaultAsync();

                if (student != null)
                {
                    dto.AttendanceRate = await _context.vw_StudentAttendanceRates
                        .AsNoTracking()
                        .Where(v => v.StudentID == student.StudentID)
                        .Select(v => (double)v.AttendanceRate)
                        .FirstOrDefaultAsync();

                    dto.UpcomingAssessments = await _context.Assessments
                        .AsNoTracking()
                        .Where(a => a.GradeID == student.GradeID && a.DueDate >= DateOnly.FromDateTime(DateTime.Today))
                        .OrderBy(a => a.DueDate)
                        .Take(3)
                        .Select(a => new UpcomingAssessmentDto
                        {
                            Name = a.AssessmentName,
                            Subject = a.Subject.Description,
                            DueDate = a.DueDate.Value
                        })
                        .ToListAsync();
                }
            }
        }

        return Ok(ApiResponse<DashboardStatsDto>.Ok(dto));
    }
}