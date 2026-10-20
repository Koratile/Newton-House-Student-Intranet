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
public class DashboardController : ControllerBase
{
    private readonly DBContext _context;

    public DashboardController(DBContext context) => _context = context;

    [HttpGet("stats")]
    public async Task<ActionResult<ApiResponse<DashboardStatsDto>>> GetStats()
    {
        var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "0");
        var role = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;

        var dto = new DashboardStatsDto { UserRole = role };

        var user = await _context.AppUsers.FindAsync(userId);
        dto.FullName = user?.FullName ?? "User";

        if (role == UserRoles.Admin)
        {
            // --- ADMIN STATS ---
            dto.TotalUsers = await _context.AppUsers.CountAsync();
            dto.Students = await _context.AppUsers.CountAsync(u => u.UserRole == UserRoles.Student);
            dto.Parents = await _context.AppUsers.CountAsync(u => u.UserRole == UserRoles.Parent);
            dto.PendingApprovals = await _context.AppUsers.CountAsync(u => !u.IsActive);

            dto.Staff.Teachers = await _context.Staff.CountAsync(s => s.JobRole == StaffMembers.Teacher);
            dto.Staff.Support = await _context.Staff.CountAsync(s => s.JobRole == StaffMembers.Administrator);
            dto.Staff.Leadership = await _context.Staff.CountAsync(s => s.JobRole == StaffMembers.HeadOfDepartment);
        }
        else if (role == UserRoles.Teacher)
        {
            // --- TEACHER STATS ---
            var staff = await _context.Staff.FirstOrDefaultAsync(s => s.UserID == userId);
            if (staff != null)
            {
                // Assume Pending Marking = assessments with no results
                dto.PendingMarking = await _context.Assessments
                    .CountAsync(a => a.CreatedByStaffID == staff.StaffID && !a.AssessmentResults.Any());

                // Classes today (simplistic: count of timetable entries for this staff today)
                var today = DateTime.Today.DayOfWeek.ToString();
                // Note: This requires mapping DayOfWeek string to your enum. 
                // For now, just count total assignments.
                dto.ClassesToday = await _context.StaffSubjects
                    .CountAsync(ss => ss.StaffID == staff.StaffID);
            }
        }
        else if (role == UserRoles.Student)
        {
            // --- STUDENT STATS ---
            var student = await _context.Students.FirstOrDefaultAsync(s => s.UserID == userId);
            if (student != null)
            {
                dto.AttendanceRate = await _context.vw_StudentAttendanceRates
                    .Where(v => v.StudentID == student.StudentID)
                    .Select(v => (double)v.AttendanceRate)
                    .FirstOrDefaultAsync();

                dto.UpcomingAssessments = await _context.Assessments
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
        else if (role == UserRoles.Parent)
        {
            // --- PARENT STATS ---
            var child = await _context.Students
                .Where(s => s.Parents.Any(p => p.User.UserID == userId))
                .Select(s => new { s.StudentID, s.GradeID })
                .FirstOrDefaultAsync();

            if (child != null)
            {
                dto.AttendanceRate = await _context.vw_StudentAttendanceRates
                    .Where(v => v.StudentID == child.StudentID)
                    .Select(v => (double)v.AttendanceRate)
                    .FirstOrDefaultAsync();

                dto.UpcomingAssessments = await _context.Assessments
                    .Where(a => a.GradeID == child.GradeID && a.DueDate >= DateOnly.FromDateTime(DateTime.Today))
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

        return Ok(ApiResponse<DashboardStatsDto>.Ok(dto));
    }
}