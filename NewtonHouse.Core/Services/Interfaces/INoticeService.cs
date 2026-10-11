#nullable disable
using NewtonHouse.Core.Data;
using NewtonHouse.Core.Dtos.Notice;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace NewtonHouse.Core.Services.Interfaces;

public interface INoticeService
{
    Task<IEnumerable<NoticeDto>> GetAllAsync();
    Task<NoticeDto> GetByIdAsync(int id);
    Task<IEnumerable<NoticeDto>> GetByTypeAsync(NoticeTypes type);
    Task<IEnumerable<NoticeDto>> GetRecentAsync(int count);
    Task<NoticeDto> CreateAsync(CreateNoticeDto dto);
    Task<bool> UpdateAsync(UpdateNoticeDto dto);
    Task<bool> DeleteAsync(int id);
}