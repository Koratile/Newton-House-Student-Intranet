#nullable disable
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NewtonHouse.Core.Dtos.Common;
using NewtonHouse.Core.Services;
using NewtonHouse.Core.Dtos.People;

namespace NewtonHouse.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class AdminController : ControllerBase
{
    private readonly IAdminService _adminService;
    public AdminController(IAdminService adminService) => _adminService = adminService;

    [HttpPost("students")]
    public async Task<ActionResult<ApiResponse<bool>>> CreateStudent([FromBody] CreateStudentDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        try { await _adminService.CreateStudentAsync(dto); return Ok(ApiResponse<bool>.Ok(true, "Student created.")); }
        catch (Exception ex) { return BadRequest(ApiResponse<bool>.Fail(ex.Message)); }
    }

    [HttpPost("allocations/teacher")]
    public async Task<ActionResult<ApiResponse<bool>>> AllocateTeacher([FromBody] TeacherAllocationDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        try { await _adminService.AllocateTeacherAsync(dto); return Ok(ApiResponse<bool>.Ok(true, "Teacher allocated.")); }
        catch (Exception ex) { return BadRequest(ApiResponse<bool>.Fail(ex.Message)); }
    }

    [HttpPost("allocations/subjects")]
    public async Task<ActionResult<ApiResponse<bool>>> AssignSubjects([FromBody] StudentSubjectSelectionDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        try { await _adminService.AssignSubjectsToStudentAsync(dto); return Ok(ApiResponse<bool>.Ok(true, "Subjects assigned.")); }
        catch (Exception ex) { return BadRequest(ApiResponse<bool>.Fail(ex.Message)); }
    }
}