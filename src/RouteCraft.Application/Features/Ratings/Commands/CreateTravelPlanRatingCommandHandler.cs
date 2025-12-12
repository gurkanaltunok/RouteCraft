using MediatR;
using Microsoft.EntityFrameworkCore;
using RouteCraft.Application.Common.Interfaces;
using RouteCraft.Application.DTOs;
using RouteCraft.Domain.Entities;

namespace RouteCraft.Application.Features.Ratings.Commands;

public class CreateTravelPlanRatingCommandHandler : IRequestHandler<CreateTravelPlanRatingCommand, TravelPlanRatingDto>
{
    private readonly IApplicationDbContext _context;

    public CreateTravelPlanRatingCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<TravelPlanRatingDto> Handle(CreateTravelPlanRatingCommand request, CancellationToken cancellationToken)
    {
        // Validate stars (1-5)
        if (request.Stars < 1 || request.Stars > 5)
        {
            throw new ArgumentException("Stars must be between 1 and 5.");
        }

        // Check if user already rated this travel plan
        var existingRating = await _context.TravelPlanRatings
            .FirstOrDefaultAsync(r => r.TravelPlanID == request.TravelPlanID 
                                   && r.UserID == request.UserId 
                                   && !r.IsDeleted, cancellationToken);

        if (existingRating != null)
        {
            throw new InvalidOperationException("You have already rated this travel plan. Use update instead.");
        }

        // Check if travel plan exists
        var travelPlan = await _context.TravelPlans
            .FirstOrDefaultAsync(tp => tp.TravelPlanID == request.TravelPlanID && !tp.IsDeleted, cancellationToken);

        if (travelPlan == null)
        {
            throw new ArgumentException("Travel plan not found.");
        }

        // Create new rating
        var rating = new TravelPlanRating
        {
            TravelPlanID = request.TravelPlanID,
            UserID = request.UserId,
            Stars = request.Stars,
            Timestamp = DateTime.UtcNow,
            IsDeleted = false
        };

        _context.TravelPlanRatings.Add(rating);
        await _context.SaveChangesAsync(cancellationToken);

        // Update travel plan's average rating and total ratings
        await UpdateTravelPlanRatingStats(request.TravelPlanID, cancellationToken);

        // Load user for response
        var ratingWithUser = await _context.TravelPlanRatings
            .Include(r => r.User)
            .FirstOrDefaultAsync(r => r.RatingID == rating.RatingID, cancellationToken);

        return new TravelPlanRatingDto
        {
            RatingID = ratingWithUser!.RatingID,
            Stars = ratingWithUser.Stars,
            Timestamp = ratingWithUser.Timestamp,
            UserID = ratingWithUser.UserID,
            UserName = ratingWithUser.User.UserName ?? "Anonim",
            TravelPlanID = ratingWithUser.TravelPlanID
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

