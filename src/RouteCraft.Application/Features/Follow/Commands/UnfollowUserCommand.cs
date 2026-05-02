using MediatR;

namespace RouteCraft.Application.Features.Follow.Commands;

public class UnfollowUserCommand : IRequest<Unit>
{
    public string FollowerId { get; set; } = string.Empty;
    public string FollowingId { get; set; } = string.Empty;
}

