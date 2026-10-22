using NewtonHouse.Core.Data;
using NewtonHouse.Core.Dtos.Notice;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace NewtonHouse.Core.Services;

public interface INotificationService
{
    Task CreateAsync(int userId, string type, string title, string message, string? linkUrl = null);
    Task<List<NotificationDto>> GetForUserAsync(int userId);
    Task<int> GetUnreadCountAsync(int userId);
    Task MarkAsReadAsync(int notificationId, int userId);
}