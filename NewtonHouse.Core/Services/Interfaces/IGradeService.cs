#nullable disable
using NewtonHouse.Core.Dtos.Grade;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace NewtonHouse.Core.Services.Interfaces;

public interface IGradeService
{
    Task<IEnumerable<GradeDto>> GetAllAsync();
    Task<GradeDto> GetByIdAsync(int id);
    Task<GradeDto> CreateAsync(CreateGradeDto dto);
    Task<bool> UpdateAsync(UpdateGradeDto dto);
    Task<bool> DeleteAsync(int id);
}
