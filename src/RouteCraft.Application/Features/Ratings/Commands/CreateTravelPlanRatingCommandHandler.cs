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

        // Check if user already rated this travel plan (only non-deleted ratings)
        var existingRating = await _context.TravelPlanRatings
            .FirstOrDefaultAsync(r => r.TravelPlanID == request.TravelPlanID 
                                   && r.UserID == request.UserId 
                                   && !r.IsDeleted, cancellationToken);

        if (existingRating != null)
        {
            // If user already has a rating, they should update it instead of creating a new one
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
        
        try
        {
            await _context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex)
        {
            // Check if this is a duplicate key error by examining the exception message
            // SQL Server error 2601 indicates duplicate key violation on unique index
            bool isDuplicateKeyError = ex.InnerException?.Message?.Contains("duplicate key") == true ||
                                       ex.InnerException?.Message?.Contains("2601") == true ||
                                       ex.Message?.Contains("duplicate key") == true ||
                                       ex.Message?.Contains("2601") == true;
            
            if (isDuplicateKeyError)
            {
                // SQL Server duplicate key error (unique constraint violation) - Error 2601
                // This can happen if two requests come in at the same time (race condition)
                // Check if rating was actually created by the concurrent request
                var duplicateCheck = await _context.TravelPlanRatings
                    .FirstOrDefaultAsync(r => r.TravelPlanID == request.TravelPlanID 
                                           && r.UserID == request.UserId 
                                           && !r.IsDeleted, cancellationToken);
                
                if (duplicateCheck != null)
                {
                    // Rating was created by another concurrent request, return it
                    await UpdateTravelPlanRatingStats(request.TravelPlanID, cancellationToken);
                    
                    var existingRatingWithUser = await _context.TravelPlanRatings
                        .Include(r => r.User)
                        .FirstOrDefaultAsync(r => r.RatingID == duplicateCheck.RatingID, cancellationToken);

                    return new TravelPlanRatingDto
                    {
                        RatingID = existingRatingWithUser!.RatingID,
                        Stars = existingRatingWithUser.Stars,
                        Timestamp = existingRatingWithUser.Timestamp,
                        UserID = existingRatingWithUser.UserID,
                        UserName = existingRatingWithUser.User.UserName ?? "Anonim",
                        TravelPlanID = existingRatingWithUser.TravelPlanID
                    };
                }
            }
            
            // If we get here, something else went wrong or it's not a duplicate key error
            throw new InvalidOperationException("You have already rated this travel plan. Use update instead.");
        }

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

