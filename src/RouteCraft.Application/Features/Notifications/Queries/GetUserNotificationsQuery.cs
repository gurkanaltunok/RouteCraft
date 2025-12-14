using MediatR;
using RouteCraft.Application.DTOs.Notification;

namespace RouteCraft.Application.Features.Notifications.Queries;

public class GetUserNotificationsQuery : IRequest<List<NotificationDto>>
{
    public string UserId { get; set; } = string.Empty;
    public bool UnreadOnly { get; set; } = false;
    public int Skip { get; set; } = 0;
    public int Take { get; set; } = 50;
}

