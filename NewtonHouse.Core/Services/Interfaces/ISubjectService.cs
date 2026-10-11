#nullable disable
using NewtonHouse.Core.Dtos.Subject;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace NewtonHouse.Core.Services.Interfaces;

public interface ISubjectService
{
    Task<IEnumerable<SubjectDto>> GetAllAsync();
    Task<SubjectDto> GetByIdAsync(int id);
    Task<SubjectDto> CreateAsync(CreateSubjectDto dto);
    Task<bool> UpdateAsync(UpdateSubjectDto dto);
    Task<bool> DeleteAsync(int id);
}
