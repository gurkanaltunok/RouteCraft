using MediatR;
using Microsoft.EntityFrameworkCore;
using RouteCraft.Application.Common.Interfaces;
using RouteCraft.Application.DTOs;
using RouteCraft.Domain.Entities;

namespace RouteCraft.Application.Features.Favorites.Commands;

public class AddFavoriteCommandHandler : IRequestHandler<AddFavoriteCommand, UserFavoriteTripDto>
{
    private readonly IApplicationDbContext _context;

    public AddFavoriteCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<UserFavoriteTripDto> Handle(AddFavoriteCommand request, CancellationToken cancellationToken)
    {
        // Check if travel plan exists
        var travelPlan = await _context.TravelPlans
            .FirstOrDefaultAsync(tp => tp.TravelPlanID == request.TravelPlanID && !tp.IsDeleted, cancellationToken);

        if (travelPlan == null)
        {
            throw new ArgumentException("Travel plan not found.");
        }

        // Check if already favorited
        var existingFavorite = await _context.UserFavoriteTrips
            .FirstOrDefaultAsync(f => f.UserID == request.UserId && f.TravelPlanID == request.TravelPlanID, cancellationToken);

        if (existingFavorite != null)
        {
            throw new InvalidOperationException("This travel plan is already in your favorites.");
        }

        // Create new favorite
        var favorite = new UserFavoriteTrip
        {
            UserID = request.UserId,
            TravelPlanID = request.TravelPlanID,
            FavoritedAt = DateTime.UtcNow
        };

        _context.UserFavoriteTrips.Add(favorite);
        await _context.SaveChangesAsync(cancellationToken);

        return new UserFavoriteTripDto
        {
            UserID = favorite.UserID,
            TravelPlanID = favorite.TravelPlanID,
            FavoritedAt = favorite.FavoritedAt,
            TravelPlanTitle = travelPlan.Title
        };
    }
}

