using MediatR;
using RouteCraft.Application.DTOs.Follow;

namespace RouteCraft.Application.Features.Follow.Queries;

public class GetFollowStatusQuery : IRequest<FollowStatusDto>
{
    public string CurrentUserId { get; set; } = string.Empty;
    public string TargetUserId { get; set; } = string.Empty;
}

