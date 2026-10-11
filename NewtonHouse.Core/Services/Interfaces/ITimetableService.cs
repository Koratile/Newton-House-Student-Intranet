#nullable disable
using NewtonHouse.Core.Dtos.Timetable;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace NewtonHouse.Core.Services.Interfaces;

public interface ITimetableService
{
    Task<IEnumerable<TimetableDto>> GetByGradeAsync(int gradeId);
    Task<IEnumerable<TimetableDto>> GetByStaffAsync(int staffId);
    Task<TimetableDto> GetByIdAsync(int id);
    Task<TimetableDto> CreateAsync(CreateTimetableDto dto);
    Task<bool> DeleteAsync(int id);
}