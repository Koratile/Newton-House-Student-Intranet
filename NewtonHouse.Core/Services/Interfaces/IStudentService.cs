#nullable disable
using NewtonHouse.Core.Dtos.Student;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace NewtonHouse.Core.Services.Interfaces;

public interface IStudentService
{
    Task<IEnumerable<StudentDto>> GetAllAsync();
    Task<StudentDto> GetByIdAsync(int id);
    Task<IEnumerable<StudentDto>> GetByGradeAsync(int gradeId);
    Task<StudentDto> CreateAsync(CreateStudentDto dto);
    Task<bool> UpdateAsync(UpdateStudentDto dto);
    Task<bool> DeleteAsync(int id);
    Task<bool> RecalculateAttendanceRateAsync(int studentId);
}