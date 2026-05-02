using MediatR;
using Microsoft.EntityFrameworkCore;
using RouteCraft.Application.Common.Interfaces;
using RouteCraft.Application.DTOs.Follow;

namespace RouteCraft.Application.Features.Follow.Queries;

public class GetUserProfileQueryHandler : IRequestHandler<GetUserProfileQuery, UserProfileSummaryDto>
{
    private readonly IApplicationDbContext _context;

    public GetUserProfileQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<UserProfileSummaryDto> Handle(GetUserProfileQuery request, CancellationToken cancellationToken)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Id == request.TargetUserId, cancellationToken);

        if (user == null)
        {
            throw new ArgumentException("User not found.");
        }

        var followerCount = await _context.UserFollows
            .CountAsync(f => f.FollowingId == request.TargetUserId, cancellationToken);

        var followingCount = await _context.UserFollows
            .CountAsync(f => f.FollowerId == request.TargetUserId, cancellationToken);

        var travelPlanCount = await _context.TravelPlans
            .CountAsync(tp => tp.CreatorId == request.TargetUserId && !tp.IsDeleted, cancellationToken);

        var isFollowing = !string.IsNullOrEmpty(request.CurrentUserId) && 
                          request.CurrentUserId != request.TargetUserId && 
                          await _context.UserFollows
                              .AnyAsync(f => f.FollowerId == request.CurrentUserId && f.FollowingId == request.TargetUserId, cancellationToken);

        var isFollowedBy = !string.IsNullOrEmpty(request.CurrentUserId) &&
                           request.CurrentUserId != request.TargetUserId &&
                           await _context.UserFollows
                               .AnyAsync(f => f.FollowerId == request.TargetUserId && f.FollowingId == request.CurrentUserId, cancellationToken);

        // Email sadece kullanıcı kendi profiline bakarken gösterilsin
        var isOwnProfile = !string.IsNullOrEmpty(request.CurrentUserId) && request.CurrentUserId == request.TargetUserId;

        return new UserProfileSummaryDto
        {
            UserId = user.Id,
            UserName = user.UserName ?? string.Empty,
            Email = isOwnProfile ? user.Email : null,
            ProfileImageUrl = user.ProfileImageUrl,
            Bio = user.Bio,
            FollowerCount = followerCount,
            FollowingCount = followingCount,
            TravelPlanCount = travelPlanCount,
            IsFollowing = isFollowing,
            IsFollowedBy = isFollowedBy,
            CreatedAt = user.CreatedAt
        };
    }
}

