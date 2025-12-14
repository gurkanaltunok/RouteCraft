using MediatR;
using Microsoft.EntityFrameworkCore;
using RouteCraft.Application.Common.Interfaces;
using RouteCraft.Application.DTOs;

namespace RouteCraft.Application.Features.Ratings.Commands;

public class UpdateTravelPlanRatingCommandHandler : IRequestHandler<UpdateTravelPlanRatingCommand, TravelPlanRatingDto>
{
    private readonly IApplicationDbContext _context;

    public UpdateTravelPlanRatingCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<TravelPlanRatingDto> Handle(UpdateTravelPlanRatingCommand request, CancellationToken cancellationToken)
    {
        // Validate stars (1-5)
        if (request.Stars < 1 || request.Stars > 5)
        {
            throw new ArgumentException("Stars must be between 1 and 5.");
        }

        var rating = await _context.TravelPlanRatings
            .Include(r => r.User)
            .FirstOrDefaultAsync(r => r.RatingID == request.RatingID && !r.IsDeleted, cancellationToken);

        if (rating == null)
        {
            throw new InvalidOperationException("Rating not found.");
        }

        // Check if user owns this rating
        if (rating.UserID != request.UserId)
        {
            throw new UnauthorizedAccessException("You can only update your own ratings.");
        }

        rating.Stars = request.Stars;
        rating.Timestamp = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        // Update travel plan's average rating
        await UpdateTravelPlanRatingStats(rating.TravelPlanID, cancellationToken);

        return new TravelPlanRatingDto
        {
            RatingID = rating.RatingID,
            Stars = rating.Stars,
            Timestamp = rating.Timestamp,
            UserID = rating.UserID,
            UserName = rating.User.UserName ?? "Anonim",
            TravelPlanID = rating.TravelPlanID
        };
    }

    private async Task UpdateTravelPlanRatingStats(int travelPlanId, CancellationToken cancellationToken)
    {
        var ratings = await _context.TravelPlanRatings
            .Where(r => r.TravelPlanID == travelPlanId && !r.IsDeleted)
            .ToListAsync(cancellationToken);

        var travelPlan = await _context.TravelPlans
            .FirstOrDefaultAsync(tp => tp.TravelPlanID == travelPlanId, cancellationToken);

        if (travelPlan != null && ratings.Any())
        {
            travelPlan.TotalRatings = ratings.Count;
            travelPlan.AverageRating = (decimal)ratings.Average(r => r.Stars);
        }
        else if (travelPlan != null)
        {
            travelPlan.TotalRatings = 0;
            travelPlan.AverageRating = 0;
        }

        await _context.SaveChangesAsync(cancellationToken);
    }
}

