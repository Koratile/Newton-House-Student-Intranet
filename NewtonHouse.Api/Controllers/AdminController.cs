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
public class AdminController(IAdminService adminService, ILogger<AdminController> logger) : ControllerBase
{
    //==========CREATE STUDENT============
    [HttpPost("students")]
    public async Task<ActionResult<ApiResponse<bool>>> CreateStudent([FromBody] CreateStudentDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        try
        {
            await adminService.CreateStudentAsync(dto);
            return Ok(ApiResponse<bool>.Ok(true, "Student created."));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ApiResponse<bool>.Fail(ex.Message));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unexpected error creating student");
            return StatusCode(500, ApiResponse<bool>.Fail("An error occurred. Please try again."));
        }
    }

    //==========CREATE STUDENT WITH PARENT============
    [HttpPost("students/with-parent")]
    public async Task<ActionResult<ApiResponse<bool>>> CreateStudentWithParent([FromBody] CreateStudentWithParentDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        try
        {
            await adminService.CreateStudentWithParentAsync(dto);
            return Ok(ApiResponse<bool>.Ok(true, "Student created with parent."));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ApiResponse<bool>.Fail(ex.Message));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unexpected error creating student with parent");
            return StatusCode(500, ApiResponse<bool>.Fail("An error occurred. Please try again."));
        }
    }

    //==========ALLOCATE TEACHER============
    [HttpPost("allocations/teacher")]
    public async Task<ActionResult<ApiResponse<bool>>> AllocateTeacher([FromBody] TeacherAllocationDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        try
        {
            await adminService.AllocateTeacherAsync(dto);
            return Ok(ApiResponse<bool>.Ok(true, "Teacher allocated."));
        }
        catch (InvalidOperationException ex) { return BadRequest(ApiResponse<bool>.Fail(ex.Message)); }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unexpected error allocating teacher");
            return StatusCode(500, ApiResponse<bool>.Fail("An error occurred. Please try again."));
        }
    }

    //==========ALLOCATE SUBJECTS============
    [HttpPost("allocations/subjects")]
    public async Task<ActionResult<ApiResponse<bool>>> AssignSubjects([FromBody] StudentSubjectSelectionDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        try
        {
            await adminService.AssignSubjectsToStudentAsync(dto);
            return Ok(ApiResponse<bool>.Ok(true, "Subjects assigned."));
        }
        catch (InvalidOperationException ex) { return BadRequest(ApiResponse<bool>.Fail(ex.Message)); }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unexpected error assigning subjects");
            return StatusCode(500, ApiResponse<bool>.Fail("An error occurred. Please try again."));
        }
    }

    //==========ALLOCATE CLASS TEACHER============
    [HttpPost("allocations/class-teacher")]
    public async Task<ActionResult<ApiResponse<bool>>> AssignClassTeacher([FromBody] ClassTeacherAssignmentDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        try
        {
            await adminService.AssignClassTeacherAsync(dto);
            return Ok(ApiResponse<bool>.Ok(true, "Class teacher assigned."));
        }
        catch (InvalidOperationException ex) { return BadRequest(ApiResponse<bool>.Fail(ex.Message)); }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unexpected error assigning class teacher");
            return StatusCode(500, ApiResponse<bool>.Fail("An error occurred. Please try again."));
        }
    }
}