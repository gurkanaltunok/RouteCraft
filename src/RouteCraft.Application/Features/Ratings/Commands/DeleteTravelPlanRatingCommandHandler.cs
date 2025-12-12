using MediatR;
using Microsoft.EntityFrameworkCore;
using RouteCraft.Application.Common.Interfaces;

namespace RouteCraft.Application.Features.Ratings.Commands;

public class DeleteTravelPlanRatingCommandHandler : IRequestHandler<DeleteTravelPlanRatingCommand, bool>
{
    private readonly IApplicationDbContext _context;

    public DeleteTravelPlanRatingCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(DeleteTravelPlanRatingCommand request, CancellationToken cancellationToken)
    {
        var rating = await _context.TravelPlanRatings
            .FirstOrDefaultAsync(r => r.RatingID == request.RatingID && !r.IsDeleted, cancellationToken);

        if (rating == null)
        {
            throw new InvalidOperationException("Rating not found.");
        }

        // Check if user owns this rating
        if (rating.UserID != request.UserId)
        {
            throw new UnauthorizedAccessException("You can only delete your own ratings.");
        }

        // Soft delete
        rating.IsDeleted = true;
        await _context.SaveChangesAsync(cancellationToken);

        // Update travel plan's average rating
        await UpdateTravelPlanRatingStats(rating.TravelPlanID, cancellationToken);

        return true;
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

