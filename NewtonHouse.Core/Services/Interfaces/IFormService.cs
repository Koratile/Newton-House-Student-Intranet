#nullable disable
using NewtonHouse.Core.Dtos.Form;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace NewtonHouse.Core.Services.Interfaces;

public interface IFormService
{
    Task<IEnumerable<FormDto>> GetAllAsync();
    Task<FormDto> GetByIdAsync(int id);
    Task<FormDto> CreateAsync(CreateFormDto dto);
    Task<bool> UpdateAsync(UpdateFormDto dto);
    Task<bool> DeleteAsync(int id);
}