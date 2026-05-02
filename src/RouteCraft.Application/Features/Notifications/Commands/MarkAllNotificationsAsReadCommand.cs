using MediatR;

namespace RouteCraft.Application.Features.Notifications.Commands;

public class MarkAllNotificationsAsReadCommand : IRequest
{
    public string UserId { get; set; } = string.Empty;
}

