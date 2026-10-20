#nullable disable
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NewtonHouse.Core.Data;
using NewtonHouse.Core.Models;

namespace NewtonHouse.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
// [Authorize(Roles = AppRoles.Admin)]
public class DashboardController : ControllerBase
{
    private readonly DBContext _context;
    public DashboardController(DBContext context) => _context = context;

    [HttpGet("stats")]
    public async Task<IActionResult> GetStats()
    {
        try
        {
            var totalUsers = await _context.AppUsers.CountAsync();
            var students = await _context.AppUsers.CountAsync(u => u.UserRole == UserRoles.Student);
            var parents = await _context.AppUsers.CountAsync(u => u.UserRole == UserRoles.Parent);
            var pendingApprovals = await _context.AppUsers.CountAsync(u => u.IsActive == false);

            var teachers = await _context.Staff.CountAsync(s => s.JobRole == StaffMembers.Teacher);
            var support = await _context.Staff.CountAsync(s => s.JobRole == StaffMembers.Administrator);
            var leadership = await _context.Staff.CountAsync(s => s.JobRole == StaffMembers.HeadOfDepartment);

            return Ok(new
            {
                success = true,
                data = new
                {
                    totalUsers,
                    students,
                    parents,
                    pendingApprovals,
                    staff = new { teachers, support, leadership }
                }
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                success = false,
                error = "Failed to load dashboard stats",
                details = ex.Message
            });
        }
    }
}