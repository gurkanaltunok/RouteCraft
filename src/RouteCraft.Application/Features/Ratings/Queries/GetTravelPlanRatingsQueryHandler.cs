using MediatR;
using Microsoft.EntityFrameworkCore;
using RouteCraft.Application.Common.Interfaces;
using RouteCraft.Application.DTOs;
using RouteCraft.Domain.Entities;

namespace RouteCraft.Application.Features.Ratings.Queries;

public class GetTravelPlanRatingsQueryHandler : IRequestHandler<GetTravelPlanRatingsQuery, List<TravelPlanRatingDto>>
{
    private readonly IApplicationDbContext _context;

    public GetTravelPlanRatingsQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<TravelPlanRatingDto>> Handle(GetTravelPlanRatingsQuery request, CancellationToken cancellationToken)
    {
        var ratings = await _context.TravelPlanRatings
            .Where(r => r.TravelPlanID == request.TravelPlanID && !r.IsDeleted)
            .Include(r => r.User)
            .OrderByDescending(r => r.Timestamp)
            .Select(r => new TravelPlanRatingDto
            {
                RatingID = r.RatingID,
                Stars = r.Stars,
                Timestamp = r.Timestamp,
                UserID = r.UserID,
                UserName = r.User.UserName ?? "Anonim",
                TravelPlanID = r.TravelPlanID
            })
            .ToListAsync(cancellationToken);

        return ratings;
    }
}

