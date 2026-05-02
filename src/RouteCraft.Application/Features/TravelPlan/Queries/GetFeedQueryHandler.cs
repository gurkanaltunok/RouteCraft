using MediatR;
using Microsoft.EntityFrameworkCore;
using RouteCraft.Application.Common.Interfaces;
using RouteCraft.Application.DTOs.TravelPlan;
using System.Text.Json;

namespace RouteCraft.Application.Features.TravelPlan.Queries;

public class GetFeedQueryHandler : IRequestHandler<GetFeedQuery, List<TravelPlanDto>>
{
    private readonly IApplicationDbContext _context;

    public GetFeedQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<TravelPlanDto>> Handle(GetFeedQuery request, CancellationToken cancellationToken)
    {
        // Get user IDs that the current user is following
        var followingIds = await _context.UserFollows
            .Where(uf => uf.FollowerId == request.UserId)
            .Select(uf => uf.FollowingId)
            .ToListAsync(cancellationToken);

        // Include current user's own plans
        followingIds.Add(request.UserId);

        // Only show public plans or user's own private plans
        var travelPlansQuery = _context.TravelPlans
            .Include(tp => tp.Creator)
            .Where(tp => followingIds.Contains(tp.CreatorId) && !tp.IsDeleted && (!tp.IsPrivate || tp.CreatorId == request.UserId))
            .OrderByDescending(tp => tp.TravelPlanID)
            .Skip(request.Skip)
            .Take(request.Take);

        var travelPlansList = await travelPlansQuery.ToListAsync(cancellationToken);

        // Map to DTOs with ratings
        var travelPlans = new List<TravelPlanDto>();
        foreach (var tp in travelPlansList)
        {
            var ratings = await _context.TravelPlanRatings
                .Where(r => r.TravelPlanID == tp.TravelPlanID && !r.IsDeleted)
                .ToListAsync(cancellationToken);

            var averageRating = ratings.Any() ? (decimal)ratings.Average(r => r.Stars) : 0m;

            // Deserialize stops from JSON
            List<StopDto>? stops = null;
            if (!string.IsNullOrEmpty(tp.StopsJson))
            {
                try
                {
                    stops = JsonSerializer.Deserialize<List<StopDto>>(tp.StopsJson);
                }
                catch (JsonException)
                {
                    // If deserialization fails, leave stops as null
                }
            }

            travelPlans.Add(new TravelPlanDto
            {
                TravelPlanID = tp.TravelPlanID,
                Title = tp.Title,
                Description = tp.Description,
                Type = tp.Type,
                Difficulty = tp.Difficulty,
                TotalDistanceInMeters = tp.TotalDistanceInMeters,
                TotalElevationGainInMeters = tp.TotalElevationGainInMeters,
                RoutePath = tp.RoutePath?.Coordinates.Select(c => new CoordinateDto
                {
                    Longitude = c.X,
                    Latitude = c.Y
                }).ToList(),
                CreatorId = tp.CreatorId,
                CreatorName = tp.Creator?.UserName ?? tp.Creator?.Email ?? "Unknown",
                AverageRating = averageRating,
                TotalRatings = ratings.Count,
                CoverImageUrl = tp.CoverImageUrl,
                CreatedAt = tp.CreatedAt,
                Stops = stops,
                IsPrivate = tp.IsPrivate
            });
        }

        return travelPlans;
    }
}

