#nullable disable
using NewtonHouse.Core.Dtos.Attendance;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace NewtonHouse.Core.Services.Interfaces;

public interface IAttendanceService
{
    Task<IEnumerable<AttendanceRecordDto>> GetAllAsync();
    Task<AttendanceRecordDto> GetByIdAsync(int id);
    Task<IEnumerable<AttendanceRecordDto>> GetByStudentAsync(int studentId);
    Task<IEnumerable<AttendanceRecordDto>> GetByStudentAndDateRangeAsync(int studentId, DateOnly from, DateOnly to);
    Task<AttendanceRecordDto> CreateAsync(CreateAttendanceDto dto);
    Task<bool> UpdateAsync(UpdateAttendanceDto dto);
    Task<bool> DeleteAsync(int id);
}