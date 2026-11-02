using NewtonHouse.Core.Data;

namespace NewtonHouse.Core.Dtos.Operations;

public class NotificationDto
{
    public int NotificationId { get; set; }
    public int UserID { get; set; }             // was string UserId — int matches AppUser.UserID
    public NotificationType Type { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public bool IsRead { get; set; }
    public DateTime CreatedAt { get; set; }
    public string? LinkUrl { get; set; }
}