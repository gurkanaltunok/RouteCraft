using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RouteCraft.Application.DTOs.Notification;
using RouteCraft.Application.Features.Notifications.Commands;
using RouteCraft.Application.Features.Notifications.Queries;
using System.Security.Claims;

namespace RouteCraft.API.Controllers;

using Microsoft.AspNetCore.Authentication.JwtBearer; // Bunu ekle

[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)] // <-- KİLİT NOKTA BURASI
[Route("api/[controller]")]
[ApiController]
public class NotificationsController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<NotificationsController> _logger;

    public NotificationsController(IMediator mediator, ILogger<NotificationsController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    private string GetCurrentUserId()
    {
        return User.FindFirst(ClaimTypes.NameIdentifier)?.Value
               ?? User.FindFirst("sub")?.Value
               ?? throw new UnauthorizedAccessException("User ID not found in token.");
    }

    /// <summary>
    /// Get notifications for the current user
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(List<NotificationDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<List<NotificationDto>>> GetNotifications(
        [FromQuery] bool unreadOnly = false,
        [FromQuery] int skip = 0,
        [FromQuery] int take = 50)
    {
        var userId = GetCurrentUserId();
        var query = new GetUserNotificationsQuery
        {
            UserId = userId,
            UnreadOnly = unreadOnly,
            Skip = skip,
            Take = take
        };
        var notifications = await _mediator.Send(query);
        return Ok(notifications);
    }

    /// <summary>
    /// Get unread notification count
    /// </summary>
    [HttpGet("unread/count")]
    [ProducesResponseType(typeof(int), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<int>> GetUnreadCount()
    {
        var userId = GetCurrentUserId();
        var query = new GetUnreadNotificationCountQuery { UserId = userId };
        var count = await _mediator.Send(query);
        return Ok(count);
    }

    /// <summary>
    /// Mark a notification as read
    /// </summary>
    [HttpPut("{id}/read")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> MarkAsRead(int id)
    {
        var userId = GetCurrentUserId();
        var command = new MarkNotificationAsReadCommand
        {
            NotificationID = id,
            UserId = userId
        };
        await _mediator.Send(command);
        return NoContent();
    }

    /// <summary>
    /// Mark all notifications as read
    /// </summary>
    [HttpPut("read-all")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> MarkAllAsRead()
    {
        var userId = GetCurrentUserId();
        var command = new MarkAllNotificationsAsReadCommand { UserId = userId };
        await _mediator.Send(command);
        return NoContent();
    }

    /// <summary>
    /// Create a notification (internal use)
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(NotificationDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<NotificationDto>> CreateNotification([FromBody] CreateNotificationDto dto)
    {
        var command = new CreateNotificationCommand
        {
            UserId = dto.UserId,
            Type = dto.Type,
            Title = dto.Title,
            Message = dto.Message,
            RelatedEntityId = dto.RelatedEntityId
        };
        var notification = await _mediator.Send(command);
        return CreatedAtAction(nameof(GetNotifications), new { id = notification.NotificationID }, notification);
    }
}

