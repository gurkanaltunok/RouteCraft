using MediatR;

namespace RouteCraft.Application.Features.Notifications.Commands;

public class MarkNotificationAsReadCommand : IRequest
{
    public int NotificationID { get; set; }
    public string UserId { get; set; } = string.Empty;
}

