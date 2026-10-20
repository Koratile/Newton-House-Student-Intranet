#nullable disable
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NewtonHouse.Core.Dtos.Common;
using NewtonHouse.Core.Dtos.Admin;
using NewtonHouse.Core.Services;

namespace NewtonHouse.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")] // Entire controller is locked to Admins
public class AdminController : ControllerBase
{
    private readonly IAdminService _adminService;

    public AdminController(IAdminService adminService)
    {
        _adminService = adminService;
    }

    // ------------------------------------------------------------
    // POST /api/admin/students
    // Create a student (User + Profile + optional Subjects)
    // ------------------------------------------------------------
    [HttpPost("students")]
    public async Task<ActionResult<ApiResponse<bool>>> CreateStudent([FromBody] CreateStudentDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        try
        {
            await _adminService.CreateStudentAsync(dto);
            return Ok(ApiResponse<bool>.Ok(true, "Student created successfully."));
        }
        catch (Exception ex)
        {
            return BadRequest(ApiResponse<bool>.Fail(ex.Message));
        }
    }

    // ------------------------------------------------------------
    // POST /api/admin/allocations/teacher
    // Allocate a teacher to a subject and grade
    // ------------------------------------------------------------
    [HttpPost("allocations/teacher")]
    public async Task<ActionResult<ApiResponse<bool>>> AllocateTeacher([FromBody] TeacherAllocationDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        try
        {
            await _adminService.AllocateTeacherAsync(dto);
            return Ok(ApiResponse<bool>.Ok(true, "Teacher allocated successfully."));
        }
        catch (Exception ex)
        {
            return BadRequest(ApiResponse<bool>.Fail(ex.Message));
        }
    }

    // ------------------------------------------------------------
    // POST /api/admin/allocations/subjects
    // Assign subjects to an existing student
    // ------------------------------------------------------------
    [HttpPost("allocations/subjects")]
    public async Task<ActionResult<ApiResponse<bool>>> AssignSubjects([FromBody] StudentSubjectSelectionDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        try
        {
            await _adminService.AssignSubjectsToStudentAsync(dto);
            return Ok(ApiResponse<bool>.Ok(true, "Subjects assigned successfully."));
        }
        catch (Exception ex)
        {
            return BadRequest(ApiResponse<bool>.Fail(ex.Message));
        }
    }
}