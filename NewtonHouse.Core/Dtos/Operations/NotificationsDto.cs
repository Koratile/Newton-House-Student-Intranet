using NewtonHouse.Core.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace NewtonHouse.Core.Dtos.Operations;

public class NotificationDto
{
    public int NotificationId { get; set; }
    public string UserId { get; set; } = string.Empty;        // Identity user id
    public NotificationType Type { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public bool IsRead { get; set; }
    public DateTime CreatedAt { get; set; }
    public string? LinkUrl { get; set; }                       // optional deep-link
}
