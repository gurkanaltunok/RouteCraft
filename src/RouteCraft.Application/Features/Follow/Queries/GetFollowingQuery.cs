using MediatR;
using RouteCraft.Application.DTOs.Follow;

namespace RouteCraft.Application.Features.Follow.Queries;

public class GetFollowingQuery : IRequest<List<UserFollowDto>>
{
    public string UserId { get; set; } = string.Empty;
}

