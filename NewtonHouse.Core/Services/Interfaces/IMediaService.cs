#nullable disable
using NewtonHouse.Core.Dtos.Media;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace NewtonHouse.Core.Services.Interfaces;

public interface IMediaService
{
    Task<IEnumerable<MediaDto>> GetAllAsync();
    Task<MediaDto> GetByIdAsync(int id);
    Task<IEnumerable<MediaDto>> GetByGradeAsync(int gradeId);
    Task<MediaDto> CreateAsync(CreateMediaDto dto);
    Task<bool> DeleteAsync(int id);
}