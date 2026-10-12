#nullable disable
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NewtonHouse.Core.Data;

namespace NewtonHouse.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    // [Authorize(Roles = AppRoles.Admin)] // Temporarily disabled for testing
    public class DashboardController : ControllerBase
    {
        private readonly DBContext _context;

        public DashboardController(DBContext context)
        {
            _context = context;
        }

        [HttpGet("stats")]
        public async Task<IActionResult> GetStats()
        {
            try
            {
                // 1. Top Stats
                var totalUsers = await _context.Users.CountAsync();
                var students = await _context.Users.CountAsync(u => u.UserRole.ToString() == "Student");
                var parents = await _context.Users.CountAsync(u => u.UserRole.ToString() == "Parent");
                var pendingApprovals = await _context.Users.CountAsync(u => u.IsActive == false);

                // 2. Staff Overview
                var teachers = await _context.Staff.CountAsync(s => s.JobRole == StaffMembers.Teacher);
                var support = await _context.Staff.CountAsync(s => s.JobRole == StaffMembers.Administrator);
                var leadership = await _context.Staff.CountAsync(s => s.JobRole == StaffMembers.HeadOfDepartment);

                // 3. Return consistent JSON format
                return Ok(new
                {
                    success = true,
                    data = new
                    {
                        totalUsers,
                        students,
                        parents,
                        pendingApprovals,
                        staff = new
                        {
                            teachers,
                            support,
                            leadership
                        }
                    }
                });
            }
            catch (Exception ex)
            {
                // Error handling with meaningful message (checklist requirement)
                return StatusCode(500, new
                {
                    success = false,
                    error = "Failed to load dashboard stats",
                    details = ex.Message
                });
            }
        }
    }
}
