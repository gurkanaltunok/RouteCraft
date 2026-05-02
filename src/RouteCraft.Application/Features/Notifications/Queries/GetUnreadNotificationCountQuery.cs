using MediatR;

namespace RouteCraft.Application.Features.Notifications.Queries;

public class GetUnreadNotificationCountQuery : IRequest<int>
{
    public string UserId { get; set; } = string.Empty;
}

