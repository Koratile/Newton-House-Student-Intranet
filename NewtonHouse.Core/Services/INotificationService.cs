using NewtonHouse.Core.Data;
using NewtonHouse.Core.Dtos.Operations;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace NewtonHouse.Core.Services;

public interface INotificationService
{
    Task CreateAsync(string userId, NotificationType type, string title, string message, string? linkUrl = null);
    Task<List<NotificationDto>> GetForUserAsync(string userId, int take = 20);
    Task MarkAsReadAsync(int notificationId, string userId);
    Task<int> GetUnreadCountAsync(string userId);
}