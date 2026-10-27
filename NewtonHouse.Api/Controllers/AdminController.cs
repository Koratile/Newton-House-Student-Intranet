#nullable disable
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NewtonHouse.Core.Dtos.Common;
using NewtonHouse.Core.Dtos.People;
using NewtonHouse.Core.Services;

namespace NewtonHouse.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
[Authorize(Roles = "Admin,Administrator")]
public class AdminController(IAdminService adminService) : ControllerBase
{
    private readonly IAdminService _adminService = adminService;

    //==========CREATE STUDENT============

    [HttpPost("students")]
    public async Task<ActionResult<ApiResponse<bool>>> CreateStudent([FromBody] CreateStudentDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        try { await _adminService.CreateStudentAsync(dto); return Ok(ApiResponse<bool>.Ok(true, "Student created.")); }
        catch (Exception ex) { return BadRequest(ApiResponse<bool>.Fail(ex.Message)); }
    }
    //==========ALLOCATE TEACHER============//

    [HttpPost("allocations/teacher")]
    public async Task<ActionResult<ApiResponse<bool>>> AllocateTeacher([FromBody] TeacherAllocationDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        try { await _adminService.AllocateTeacherAsync(dto); return Ok(ApiResponse<bool>.Ok(true, "Teacher allocated.")); }
        catch (Exception ex) { return BadRequest(ApiResponse<bool>.Fail(ex.Message)); }
    }
    //==========ALLOCATE SUBJECTS============//
    [HttpPost("allocations/subjects")]
    public async Task<ActionResult<ApiResponse<bool>>> AssignSubjects([FromBody] StudentSubjectSelectionDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        try { await _adminService.AssignSubjectsToStudentAsync(dto); return Ok(ApiResponse<bool>.Ok(true, "Subjects assigned.")); }
        catch (Exception ex) { return BadRequest(ApiResponse<bool>.Fail(ex.Message)); }
    }

    //==========ALLOCATE CLASS TEACHER============
    [HttpPost("allocations/class-teacher")]
    public async Task<ActionResult<ApiResponse<bool>>> AssignClassTeacher([FromBody] ClassTeacherAssignmentDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        try { await _adminService.AssignClassTeacherAsync(dto); return Ok(ApiResponse<bool>.Ok(true, "Class teacher assigned.")); }
        catch (Exception ex) { return BadRequest(ApiResponse<bool>.Fail(ex.Message)); }
    }
}