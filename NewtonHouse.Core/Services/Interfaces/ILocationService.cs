#nullable disable
using NewtonHouse.Core.Dtos.Location;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace NewtonHouse.Core.Services.Interfaces;

public interface ILocationService
{
    Task<IEnumerable<LocationDto>> GetAllAsync();
    Task<LocationDto> GetByIdAsync(int id);
    Task<LocationDto> CreateAsync(CreateLocationDto dto);
    Task<bool> DeleteAsync(int id);
}