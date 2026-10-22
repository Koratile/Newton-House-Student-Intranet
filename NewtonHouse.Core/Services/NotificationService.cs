using Microsoft.EntityFrameworkCore;
using NewtonHouse.Core.Data;
using NewtonHouse.Core.Dtos.Notice;
using NewtonHouse.Core.Models;
using NewtonHouse.Core.Services;

namespace NewtonHouse.Api.Services;

public class NotificationService : INotificationService
{
    private readonly DBContext _db;

    public NotificationService(DBContext db)
    {
        _db = db;
    }

    public async Task CreateAsync(int userId, string type, string title, string message, string? linkUrl = null)
    {
        var notification = new Notification
        {
            UserID = userId,
            Type = type,
            Title = title,
            Message = message,
            LinkUrl = linkUrl,
            IsRead = false,
            CreatedAt = DateTime.UtcNow
        };

        _db.Notifications.Add(notification);
        await _db.SaveChangesAsync();
    }

    public async Task<List<NotificationDto>> GetForUserAsync(int userId)
    {
        return await _db.Notifications
            .AsNoTracking()
            .Where(n => n.UserID == userId)
            .OrderByDescending(n => n.CreatedAt)
            .Take(20) // Only load the 20 most recent to save bandwidth
            .Select(n => new NotificationDto
            {
                NotificationId = n.NotificationID,
                UserId = n.UserID,
                Type = n.Type,
                Title = n.Title,
                Message = n.Message,
                IsRead = n.IsRead,
                CreatedAt = n.CreatedAt,
                LinkUrl = n.LinkUrl
            })
            .ToListAsync();
    }

    public async Task<int> GetUnreadCountAsync(int userId)
    {
        return await _db.Notifications
            .AsNoTracking()
            .CountAsync(n => n.UserID == userId && !n.IsRead);
    }

    public async Task MarkAsReadAsync(int notificationId, int userId)
    {
        var notification = await _db.Notifications
            .FirstOrDefaultAsync(n => n.NotificationID == notificationId && n.UserID == userId);

        if (notification != null && !notification.IsRead)
        {
            notification.IsRead = true;
            await _db.SaveChangesAsync();
        }
    }
}