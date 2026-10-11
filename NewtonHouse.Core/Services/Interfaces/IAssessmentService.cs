#nullable disable
using NewtonHouse.Core.Dtos.Assessment;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace NewtonHouse.Core.Services.Interfaces;

public interface IAssessmentService
{
    Task<IEnumerable<AssessmentDto>> GetAllAsync();
    Task<AssessmentDto> GetByIdAsync(int id);
    Task<IEnumerable<AssessmentDto>> GetByStudentAsync(int studentId);
    Task<IEnumerable<AssessmentDto>> GetBySubjectAsync(int subjectId);
    Task<IEnumerable<AssessmentDto>> GetByStudentAndSubjectAsync(int studentId, int subjectId);
    Task<IEnumerable<AssessmentDto>> GetUpcomingByStudentAsync(int studentId, int daysAhead);
    Task<AssessmentDto> CreateAsync(CreateAssessmentDto dto);
    Task<bool> UpdateAsync(UpdateAssessmentDto dto);
    Task<bool> DeleteAsync(int id);
    Task<decimal> GetStudentSubjectAverageAsync(int studentId, int subjectId);
}