using NewtonHouse.Core.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace NewtonHouse.Core.Dtos.Operations;

public class NotificationDto
{
    public int NotificationId { get; set; }
    public int UserId { get; set; }      // Identity user id { changed to int}
    public string Type { get; set; }    // changed to string
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public bool IsRead { get; set; }
    public DateTime CreatedAt { get; set; }
    public string? LinkUrl { get; set; }                       // optional deep-link
}
