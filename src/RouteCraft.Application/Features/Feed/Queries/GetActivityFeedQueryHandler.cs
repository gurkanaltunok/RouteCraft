using MediatR;
using Microsoft.EntityFrameworkCore;
using RouteCraft.Application.Common.Interfaces;
using RouteCraft.Application.DTOs;
using RouteCraft.Domain.Enums;

namespace RouteCraft.Application.Features.Feed.Queries;

public class GetActivityFeedQueryHandler : IRequestHandler<GetActivityFeedQuery, List<ActivityFeedItemDto>>
{
    private readonly IApplicationDbContext _context;

    public GetActivityFeedQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<ActivityFeedItemDto>> Handle(GetActivityFeedQuery request, CancellationToken cancellationToken)
    {
        // Get user IDs that the current user is following
        var followingIds = await _context.UserFollows
            .Where(uf => uf.FollowerId == request.UserId)
            .Select(uf => uf.FollowingId)
            .ToListAsync(cancellationToken);

        // Include current user's own activities
        followingIds.Add(request.UserId);

        var activities = new List<ActivityFeedItemDto>();

        // 1. Get new routes from followed users
        var newRoutes = await _context.TravelPlans
            .Include(tp => tp.Creator)
            .Where(tp => followingIds.Contains(tp.CreatorId) && !tp.IsDeleted)
            .OrderByDescending(tp => tp.CreatedAt)
            .Take(50)
            .Select(tp => new ActivityFeedItemDto
            {
                ActivityId = tp.TravelPlanID,
                Type = ActivityType.NewRoute,
                Timestamp = tp.CreatedAt,
                ActorId = tp.CreatorId,
                ActorName = tp.Creator.UserName ?? tp.Creator.Email ?? "Unknown",
                ActorImageUrl = tp.Creator.ProfileImageUrl,
                TravelPlanId = tp.TravelPlanID,
                TravelPlanTitle = tp.Title,
                TravelPlanCoverImageUrl = tp.CoverImageUrl,
                TravelPlanType = (int)tp.Type
            })
            .ToListAsync(cancellationToken);

        activities.AddRange(newRoutes);

        // 2. Get comments from followed users (only approved comments)
        var comments = await _context.TravelPlanComments
            .Include(c => c.Author)
            .Include(c => c.TravelPlan)
            .Where(c => followingIds.Contains(c.AuthorID) && !c.IsDeleted && c.Status == CommentStatus.Approved)
            .OrderByDescending(c => c.Timestamp)
            .Take(50)
            .Select(c => new ActivityFeedItemDto
            {
                ActivityId = c.CommentID,
                Type = ActivityType.Comment,
                Timestamp = c.Timestamp,
                ActorId = c.AuthorID,
                ActorName = c.Author.UserName ?? c.Author.Email ?? "Unknown",
                ActorImageUrl = c.Author.ProfileImageUrl,
                TravelPlanId = c.TravelPlanID,
                TravelPlanTitle = c.TravelPlan.Title,
                TravelPlanCoverImageUrl = c.TravelPlan.CoverImageUrl,
                TravelPlanType = (int)c.TravelPlan.Type,
                CommentText = c.Text.Length > 100 ? c.Text.Substring(0, 100) + "..." : c.Text
            })
            .ToListAsync(cancellationToken);

        activities.AddRange(comments);

        // 3. Get ratings from followed users
        var ratings = await _context.TravelPlanRatings
            .Include(r => r.User)
            .Include(r => r.TravelPlan)
            .Where(r => followingIds.Contains(r.UserID) && !r.IsDeleted)
            .OrderByDescending(r => r.Timestamp)
            .Take(50)
            .Select(r => new ActivityFeedItemDto
            {
                ActivityId = r.RatingID,
                Type = ActivityType.Rating,
                Timestamp = r.Timestamp,
                ActorId = r.UserID,
                ActorName = r.User.UserName ?? r.User.Email ?? "Unknown",
                ActorImageUrl = r.User.ProfileImageUrl,
                TravelPlanId = r.TravelPlanID,
                TravelPlanTitle = r.TravelPlan.Title,
                TravelPlanCoverImageUrl = r.TravelPlan.CoverImageUrl,
                TravelPlanType = (int)r.TravelPlan.Type,
                RatingStars = r.Stars
            })
            .ToListAsync(cancellationToken);

        activities.AddRange(ratings);

        // 4. Get favorites from followed users
        var favorites = await _context.UserFavoriteTrips
            .Include(f => f.User)
            .Include(f => f.TravelPlan)
            .Where(f => followingIds.Contains(f.UserID) && !f.TravelPlan.IsDeleted)
            .OrderByDescending(f => f.FavoritedAt)
            .Take(50)
            .Select(f => new ActivityFeedItemDto
            {
                ActivityId = f.TravelPlanID,
                Type = ActivityType.Favorite,
                Timestamp = f.FavoritedAt,
                ActorId = f.UserID,
                ActorName = f.User.UserName ?? f.User.Email ?? "Unknown",
                ActorImageUrl = f.User.ProfileImageUrl,
                TravelPlanId = f.TravelPlanID,
                TravelPlanTitle = f.TravelPlan.Title,
                TravelPlanCoverImageUrl = f.TravelPlan.CoverImageUrl,
                TravelPlanType = (int)f.TravelPlan.Type
            })
            .ToListAsync(cancellationToken);

        activities.AddRange(favorites);

        // 5. Get follow activities (when followed users start following someone new)
        var follows = await _context.UserFollows
            .Include(uf => uf.Follower)
            .Include(uf => uf.Following)
            .Where(uf => followingIds.Contains(uf.FollowerId) && uf.FollowerId != request.UserId)
            .OrderByDescending(uf => uf.FollowedAt)
            .Take(30)
            .Select(uf => new ActivityFeedItemDto
            {
                ActivityId = uf.UserFollowID,
                Type = ActivityType.Follow,
                Timestamp = uf.FollowedAt,
                ActorId = uf.FollowerId,
                ActorName = uf.Follower.UserName ?? uf.Follower.Email ?? "Unknown",
                ActorImageUrl = uf.Follower.ProfileImageUrl,
                TargetUserId = uf.FollowingId,
                TargetUserName = uf.Following.UserName ?? uf.Following.Email ?? "Unknown",
                TargetUserImageUrl = uf.Following.ProfileImageUrl
            })
            .ToListAsync(cancellationToken);

        activities.AddRange(follows);

        // Sort all activities by timestamp and apply pagination
        var sortedActivities = activities
            .OrderByDescending(a => a.Timestamp)
            .Skip(request.Skip)
            .Take(request.Take)
            .ToList();

        return sortedActivities;
    }
}
