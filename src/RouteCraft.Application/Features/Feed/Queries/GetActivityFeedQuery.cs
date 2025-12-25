using MediatR;
using RouteCraft.Application.DTOs;

namespace RouteCraft.Application.Features.Feed.Queries;

public class GetActivityFeedQuery : IRequest<List<ActivityFeedItemDto>>
{
    public string UserId { get; set; } = string.Empty;
    public int Skip { get; set; } = 0;
    public int Take { get; set; } = 20;
}
