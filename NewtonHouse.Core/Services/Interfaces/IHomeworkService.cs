#nullable disable
using NewtonHouse.Core.Dtos.Homework;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace NewtonHouse.Core.Services.Interfaces;

public interface IHomeworkService
{
    Task<IEnumerable<HomeworkDto>> GetAllAsync();
    Task<HomeworkDto> GetByIdAsync(int id);
    Task<IEnumerable<HomeworkDto>> GetByGradeAsync(int gradeId);
    Task<IEnumerable<HomeworkDto>> GetBySubjectAsync(int subjectId);
    Task<IEnumerable<HomeworkDto>> GetUpcomingAsync(int daysAhead);
    Task<HomeworkDto> CreateAsync(CreateHomeworkDto dto);
    Task<bool> UpdateAsync(UpdateHomeworkDto dto);
    Task<bool> DeleteAsync(int id);
}
