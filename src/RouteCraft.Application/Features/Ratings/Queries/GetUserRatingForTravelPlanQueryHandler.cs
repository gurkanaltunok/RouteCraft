using MediatR;
using Microsoft.EntityFrameworkCore;
using RouteCraft.Application.Common.Interfaces;
using RouteCraft.Application.DTOs;

namespace RouteCraft.Application.Features.Ratings.Queries;

public class GetUserRatingForTravelPlanQueryHandler : IRequestHandler<GetUserRatingForTravelPlanQuery, TravelPlanRatingDto?>
{
    private readonly IApplicationDbContext _context;

    public GetUserRatingForTravelPlanQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<TravelPlanRatingDto?> Handle(GetUserRatingForTravelPlanQuery request, CancellationToken cancellationToken)
    {
        var rating = await _context.TravelPlanRatings
            .Where(r => r.TravelPlanID == request.TravelPlanID 
                     && r.UserID == request.UserId 
                     && !r.IsDeleted)
            .Include(r => r.User)
            .Select(r => new TravelPlanRatingDto
            {
                RatingID = r.RatingID,
                Stars = r.Stars,
                Timestamp = r.Timestamp,
                UserID = r.UserID,
                UserName = r.User.UserName ?? "Anonim",
                TravelPlanID = r.TravelPlanID
            })
            .FirstOrDefaultAsync(cancellationToken);

        return rating;
    }
}

