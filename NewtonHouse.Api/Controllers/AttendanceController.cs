#nullable disable
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NewtonHouse.Core.Data;
using NewtonHouse.Core.Dtos.Attendance;
using NewtonHouse.Core.Dtos.Common;
using NewtonHouse.Core.Models;
using NewtonHouse.Core.Services;

namespace NewtonHouse.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AttendanceController : ControllerBase
{
    private readonly DBContext _context;
    private readonly IMapper _mapper;
    private readonly INotificationService _notificationService;

    public AttendanceController(DBContext context, IMapper mapper, INotificationService notificationService)
    {
        _context = context;
        _mapper = mapper;
        _notificationService = notificationService;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<IEnumerable<AttendanceRecordDto>>>> GetAll()
    {
        var list = await _context.AttendanceRecords
            .AsNoTracking()
            .Include(a => a.Student).ThenInclude(s => s.User)
            .Include(a => a.RecordedByStaff).ThenInclude(s => s.User)
            .ToListAsync();

        return Ok(ApiResponse<IEnumerable<AttendanceRecordDto>>.Ok(_mapper.Map<List<AttendanceRecordDto>>(list)));
    }

    [HttpGet("student/{studentId:int}")]
    public async Task<ActionResult<ApiResponse<IEnumerable<AttendanceRecordDto>>>> GetByStudent(int studentId)
    {
        if (!await _context.Students.AnyAsync(s => s.StudentID == studentId))
            return NotFound(ApiResponse<IEnumerable<AttendanceRecordDto>>.NotFound($"Student {studentId} not found."));

        var list = await _context.AttendanceRecords
            .AsNoTracking()
            .Where(a => a.StudentID == studentId)
            .Include(a => a.Student).ThenInclude(s => s.User)
            .Include(a => a.RecordedByStaff).ThenInclude(s => s.User)
            .OrderByDescending(a => a.AttendanceDate)
            .ToListAsync();

        return Ok(ApiResponse<IEnumerable<AttendanceRecordDto>>.Ok(_mapper.Map<List<AttendanceRecordDto>>(list)));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ApiResponse<AttendanceRecordDto>>> GetById(int id)
    {
        var record = await _context.AttendanceRecords
            .AsNoTracking()
            .Include(a => a.Student).ThenInclude(s => s.User)
            .Include(a => a.RecordedByStaff).ThenInclude(s => s.User)
            .FirstOrDefaultAsync(a => a.AttendanceID == id);

        if (record == null)
            return NotFound(ApiResponse<AttendanceRecordDto>.NotFound($"Attendance {id} not found."));

        return Ok(ApiResponse<AttendanceRecordDto>.Ok(_mapper.Map<AttendanceRecordDto>(record)));
    }

    [HttpPost]
    [Authorize(Roles = "Teacher,Admin")]
    public async Task<ActionResult<ApiResponse<AttendanceRecordDto>>> Create([FromBody] CreateAttendanceDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        if (!await _context.Students.AnyAsync(s => s.StudentID == dto.StudentID))
            return BadRequest(ApiResponse<AttendanceRecordDto>.Fail($"Student {dto.StudentID} does not exist."));

        if (dto.RecordedByStaffID.HasValue &&
            !await _context.Staff.AnyAsync(s => s.StaffID == dto.RecordedByStaffID.Value))
            return BadRequest(ApiResponse<AttendanceRecordDto>.Fail($"Staff {dto.RecordedByStaffID} does not exist."));

        var duplicate = await _context.AttendanceRecords
            .AnyAsync(a => a.StudentID == dto.StudentID && a.AttendanceDate == dto.AttendanceDate);

        if (duplicate)
            return BadRequest(ApiResponse<AttendanceRecordDto>.Fail(
                "Attendance already recorded for this student on this date."));

        var record = _mapper.Map<AttendanceRecord>(dto);
        _context.AttendanceRecords.Add(record);
        await _context.SaveChangesAsync();

        // --- NOTIFICATION TRIGGER START ---
        if (dto.StatusID == AttendanceStatusCodes.Absent || dto.StatusID == AttendanceStatusCodes.Late)
        {
            var student = await _context.Students
                .AsNoTracking()
                .Include(s => s.Parents)
                .Include(s => s.User)
                .FirstOrDefaultAsync(s => s.StudentID == dto.StudentID);

            if (student != null && student.Parents.Any())
            {
                var statusText = dto.StatusID == AttendanceStatusCodes.Absent ? "absent" : "late";
                var notificationType = dto.StatusID == AttendanceStatusCodes.Absent
                    ? NotificationType.AttendanceAbsent
                    : NotificationType.AttendanceLate;

                foreach (var parent in student.Parents)
                {
                    await _notificationService.CreateAsync(
                        parent.UserID.ToString(),
                        notificationType,
                        "Attendance Alert",
                        $"Your child, {student.User.Firstname}, was marked {statusText} on {dto.AttendanceDate:yyyy-MM-dd}.",
                        "/attendance"
                    );
                }
            }
        }
        // --- NOTIFICATION TRIGGER END ---

        var created = await _context.AttendanceRecords
            .Include(a => a.Student).ThenInclude(s => s.User)
            .Include(a => a.RecordedByStaff).ThenInclude(s => s.User)
            .FirstAsync(a => a.AttendanceID == record.AttendanceID);

        return CreatedAtAction(nameof(GetById),
            new { id = created.AttendanceID },
            ApiResponse<AttendanceRecordDto>.Ok(_mapper.Map<AttendanceRecordDto>(created), "Attendance recorded."));
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Teacher,Admin,HeadOfDepartment")]
    public async Task<ActionResult<ApiResponse<AttendanceRecordDto>>> Update(int id, [FromBody] UpdateAttendanceDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        if (id != dto.AttendanceID) return BadRequest(ApiResponse<AttendanceRecordDto>.Fail("ID mismatch."));

        var record = await _context.AttendanceRecords.FindAsync(id);
        if (record == null)
            return NotFound(ApiResponse<AttendanceRecordDto>.NotFound($"Attendance {id} not found."));

        if (!await _context.AttendanceStatuses.AnyAsync(s => s.StatusID == dto.StatusID))
            return BadRequest(ApiResponse<AttendanceRecordDto>.Fail($"Status {dto.StatusID} does not exist."));

        var oldStatus = record.StatusID;
        record.StatusID = dto.StatusID;
        record.Remarks = dto.Remarks;

        await _context.SaveChangesAsync();

        // --- NOTIFICATION TRIGGER START ---
        if (oldStatus != dto.StatusID && (dto.StatusID == AttendanceStatusCodes.Absent || dto.StatusID == AttendanceStatusCodes.Late))
        {
            var student = await _context.Students
                .AsNoTracking()
                .Include(s => s.Parents)
                .Include(s => s.User)
                .FirstOrDefaultAsync(s => s.StudentID == record.StudentID);

            if (student != null && student.Parents.Any())
            {
                var statusText = dto.StatusID == AttendanceStatusCodes.Absent ? "absent" : "late";
                var notificationType = dto.StatusID == AttendanceStatusCodes.Absent
                    ? NotificationType.AttendanceAbsent
                    : NotificationType.AttendanceLate;

                foreach (var parent in student.Parents)
                {
                    await _notificationService.CreateAsync(
                        parent.UserID.ToString(),
                        notificationType,
                        "Attendance Alert",
                        $"Your child, {student.User.Firstname}, was updated to {statusText} on {record.AttendanceDate:yyyy-MM-dd}.",
                        "/attendance"
                    );
                }
            }
        }
        // --- NOTIFICATION TRIGGER END ---

        var updated = await _context.AttendanceRecords
            .Include(a => a.Student).ThenInclude(s => s.User)
            .Include(a => a.Status)
            .Include(a => a.RecordedByStaff).ThenInclude(s => s.User)
            .FirstAsync(a => a.AttendanceID == id);

        return Ok(ApiResponse<AttendanceRecordDto>.Ok(_mapper.Map<AttendanceRecordDto>(updated), "Attendance updated."));
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse<object>>> Delete(int id)
    {
        var record = await _context.AttendanceRecords.FindAsync(id);
        if (record == null)
            return NotFound(ApiResponse<object>.NotFound($"Attendance {id} not found."));

        _context.AttendanceRecords.Remove(record);
        await _context.SaveChangesAsync();
        return Ok(ApiResponse<object>.Ok(null, "Attendance deleted."));
    }
}