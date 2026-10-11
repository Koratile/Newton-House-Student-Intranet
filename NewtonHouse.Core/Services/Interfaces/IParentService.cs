#nullable disable
using NewtonHouse.Core.Dtos.Parent;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace NewtonHouse.Core.Services.Interfaces;

public interface IParentService
{
    Task<IEnumerable<ParentDto>> GetAllAsync();
    Task<ParentDto> GetByIdAsync(int id);
    Task<IEnumerable<ParentDto>> GetByStudentAsync(int studentId);
    Task<ParentDto> CreateAsync(CreateParentDto dto);
    Task<bool> UpdateAsync(UpdateParentDto dto);
    Task<bool> DeleteAsync(int id);
}