#nullable disable
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NewtonHouse.Core.Data;
using NewtonHouse.Core.Dtos.Common;
using NewtonHouse.Core.Dtos.Dashboard;
using DayOfWeek = System.DayOfWeek;

namespace NewtonHouse.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DashboardController(DBContext context, ILogger<DashboardController> logger) : ControllerBase
{
    private readonly DBContext _context = context;
    private readonly ILogger<DashboardController> _logger = logger;

    [HttpGet("stats")]
    public async Task<ActionResult<ApiResponse<DashboardStatsDto>>> GetStats()
    {
        var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (!int.TryParse(userIdClaim, out var userId) || userId == 0)
            return Unauthorized(ApiResponse<DashboardStatsDto>.Fail("Invalid session."));

        var role = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;

        var dto = new DashboardStatsDto
        {
            UserRole = role,
            Staff = new StaffStatsDto()
        };

        var user = await _context.AppUsers.AsNoTracking().FirstOrDefaultAsync(u => u.UserID == userId);
        dto.FullName = user?.FullName ?? "User";

        if (role == UserRoles.Admin)
        {
            dto.TotalUsers = await _context.AppUsers.CountAsync();
            dto.Students = await _context.AppUsers.CountAsync(u => u.UserRole == UserRoles.Student);
            dto.Parents = await _context.AppUsers.CountAsync(u => u.UserRole == UserRoles.Parent);

            dto.PendingApprovals = await _context.Invoices
                .CountAsync(i => i.AmountPaid < i.Amount && i.StatusID != 5);

            dto.Staff.Teachers = await _context.Staff.CountAsync(s => s.User.UserRole == UserRoles.Teacher);
            dto.Staff.Support = await _context.Staff.CountAsync(s => s.User.UserRole == UserRoles.Support);
            dto.Staff.Leadership = await _context.Staff.CountAsync(s =>
                s.User.UserRole == UserRoles.HeadOfDepartment ||
                s.User.UserRole == UserRoles.Principal ||
                s.User.UserRole == UserRoles.VicePrincipal);
        }
        else if (role == UserRoles.Teacher || role == UserRoles.HeadOfDepartment)
        {
            var staff = await _context.Staff.AsNoTracking().FirstOrDefaultAsync(s => s.UserID == userId);
            if (staff != null)
            {
                dto.PendingMarking = await _context.Assessments
                    .CountAsync(a => a.CreatedByStaffID == staff.StaffID
                                 && a.AssessmentStatusID == AssessmentStatusCodes.Marking);

                var todayDow = DateTime.Today.DayOfWeek;
                byte nhDow = todayDow == DayOfWeek.Sunday ? (byte)7 : (byte)((int)todayDow);

                dto.ClassesToday = await _context.Timetables
                    .CountAsync(t => t.StaffID == staff.StaffID && t.DayOfWeek == nhDow);
            }
        }
        else if (role == UserRoles.Student || role == UserRoles.Parent)
        {
            var studentId = role == UserRoles.Student
                ? await _context.Students.Where(s => s.UserID == userId).Select(s => s.StudentID).FirstOrDefaultAsync()
                : await _context.Students.Where(s => s.Parents.Any(p => p.User.UserID == userId)).Select(s => s.StudentID).FirstOrDefaultAsync();

            if (studentId != 0)
            {
                var student = await _context.Students.AsNoTracking().Where(s => s.StudentID == studentId).Select(s => new { s.StudentID, s.GradeID }).FirstOrDefaultAsync();
                if (student != null)
                {
                    dto.AttendanceRate = await _context.vw_StudentAttendanceRates.Where(v => v.StudentID == student.StudentID).Select(v => (double?)v.AttendanceRate).FirstOrDefaultAsync() ?? 0;

                    var today = DateOnly.FromDateTime(DateTime.Today);
                    dto.UpcomingAssessments = await _context.Assessments
                        .Where(a => a.GradeID == student.GradeID && a.DueDate.HasValue && a.DueDate.Value >= today)
                        .OrderBy(a => a.DueDate).Take(3)
                        .Select(a => new UpcomingAssessmentDto { Name = a.AssessmentName, Subject = a.Subject.Description, DueDate = a.DueDate })
                        .ToListAsync();

                    dto.Notices = await _context.Notices.AsNoTracking()
                        .OrderByDescending(n => n.DatePosted).Take(3)
                        .Select(n => new DashboardNoticeDto { Title = n.NoticeName, Date = n.DatePosted })
                        .ToListAsync();

                    var todayDow = DateTime.Today.DayOfWeek;
                    byte nhDow = todayDow == DayOfWeek.Sunday ? (byte)7 : (byte)((int)todayDow);

                    dto.Timetable = await _context.Timetables.AsNoTracking()
                        .Where(t => t.GradeID == student.GradeID && t.DayOfWeek == nhDow)
                        .OrderBy(t => t.Period)
                        .Select(t => new DashboardTimetableDto { Time = t.StartTime.ToString("HH:mm"), Subject = t.Subject.Description, Teacher = t.Staff.User.FullName })
                        .ToListAsync();

                    dto.Events = await _context.Notices.AsNoTracking()
                        .Where(n => n.NoticeType == "Event" && n.DatePosted >= DateTime.UtcNow)
                        .OrderBy(n => n.DatePosted).Take(3)
                        .Select(n => new DashboardEventDto { Title = n.NoticeName, Date = n.DatePosted })
                        .ToListAsync();
                }
            }
        }

        return Ok(ApiResponse<DashboardStatsDto>.Ok(dto));
    }
}