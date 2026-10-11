#nullable disable
using NewtonHouse.Core.Dtos.Staff;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace NewtonHouse.Core.Services.Interfaces;

public interface IStaffService
{
    Task<IEnumerable<StaffDto>> GetAllAsync();
    Task<StaffDto> GetByIdAsync(int id);
    Task<StaffDto> CreateAsync(CreateStaffDto dto);
    Task<bool> UpdateAsync(UpdateStaffDto dto);
    Task<bool> DeleteAsync(int id);
}
