using MediatR;
using Microsoft.EntityFrameworkCore;
using RouteCraft.Application.Common.Interfaces;
using RouteCraft.Application.DTOs.Follow;

namespace RouteCraft.Application.Features.Follow.Queries;

public class GetFollowStatusQueryHandler : IRequestHandler<GetFollowStatusQuery, FollowStatusDto>
{
    private readonly IApplicationDbContext _context;

    public GetFollowStatusQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<FollowStatusDto> Handle(GetFollowStatusQuery request, CancellationToken cancellationToken)
    {
        var isFollowing = await _context.UserFollows
            .AnyAsync(f => f.FollowerId == request.CurrentUserId && f.FollowingId == request.TargetUserId, cancellationToken);

        var followerCount = await _context.UserFollows
            .CountAsync(f => f.FollowingId == request.TargetUserId, cancellationToken);

        var followingCount = await _context.UserFollows
            .CountAsync(f => f.FollowerId == request.TargetUserId, cancellationToken);

        return new FollowStatusDto
        {
            IsFollowing = isFollowing,
            FollowerCount = followerCount,
            FollowingCount = followingCount
        };
    }
}

