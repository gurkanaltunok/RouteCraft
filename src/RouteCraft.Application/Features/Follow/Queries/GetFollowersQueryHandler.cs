using MediatR;
using Microsoft.EntityFrameworkCore;
using RouteCraft.Application.Common.Interfaces;
using RouteCraft.Application.DTOs.Follow;

namespace RouteCraft.Application.Features.Follow.Queries;

public class GetFollowersQueryHandler : IRequestHandler<GetFollowersQuery, List<UserFollowDto>>
{
    private readonly IApplicationDbContext _context;

    public GetFollowersQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<UserFollowDto>> Handle(GetFollowersQuery request, CancellationToken cancellationToken)
    {
        var follows = await _context.UserFollows
            .Include(f => f.Follower)
            .Include(f => f.Following)
            .Where(f => f.FollowingId == request.UserId)
            .OrderByDescending(f => f.FollowedAt)
            .Select(f => new UserFollowDto
            {
                UserFollowID = f.UserFollowID,
                FollowerId = f.FollowerId,
                FollowerName = f.Follower.UserName ?? f.Follower.Email ?? string.Empty,
                FollowerImageUrl = f.Follower.ProfileImageUrl,
                FollowingId = f.FollowingId,
                FollowingName = f.Following.UserName ?? f.Following.Email ?? string.Empty,
                FollowingImageUrl = f.Following.ProfileImageUrl,
                FollowedAt = f.FollowedAt
            })
            .ToListAsync(cancellationToken);

        return follows;
    }
}

