using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NewtonHouse.Core.Dtos.Common;
using NewtonHouse.Core.Dtos.Notice;
using NewtonHouse.Core.Services;

namespace NewtonHouse.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class NotificationsController : ControllerBase
{
    private readonly INotificationService _notifications;

    public NotificationsController(INotificationService notifications)
    {
        _notifications = notifications;
    }

    private int GetUserId()
    {
        var raw = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(raw, out var id)
            ? id
            : throw new UnauthorizedAccessException("Missing or invalid user identifier in token.");
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<NotificationDto>>>> GetMyNotifications()
    {
        var result = await _notifications.GetForUserAsync(GetUserId());
        return Ok(ApiResponse<List<NotificationDto>>.Ok(result));
    }

    [HttpGet("unread-count")]
    public async Task<ActionResult<ApiResponse<int>>> GetUnreadCount()
    {
        var count = await _notifications.GetUnreadCountAsync(GetUserId());
        return Ok(ApiResponse<int>.Ok(count));
    }

    [HttpPut("{id:int}/read")]
    public async Task<ActionResult<ApiResponse<bool>>> MarkAsRead(int id)
    {
        await _notifications.MarkAsReadAsync(id, GetUserId());
        return Ok(ApiResponse<bool>.Ok(true));
    }
}