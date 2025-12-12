using MediatR;
using RouteCraft.Application.DTOs.Follow;

namespace RouteCraft.Application.Features.Follow.Queries;

public class GetFollowersQuery : IRequest<List<UserFollowDto>>
{
    public string UserId { get; set; } = string.Empty;
}

