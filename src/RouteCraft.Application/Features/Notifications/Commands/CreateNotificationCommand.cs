using MediatR;
using RouteCraft.Application.DTOs.Notification;

namespace RouteCraft.Application.Features.Notifications.Commands;

public class CreateNotificationCommand : IRequest<NotificationDto>
{
    public string UserId { get; set; } = string.Empty;
    public Domain.Enums.NotificationType Type { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string? RelatedEntityId { get; set; }
}

