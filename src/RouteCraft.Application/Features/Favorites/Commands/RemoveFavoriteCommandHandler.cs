using MediatR;
using Microsoft.EntityFrameworkCore;
using RouteCraft.Application.Common.Interfaces;

namespace RouteCraft.Application.Features.Favorites.Commands;

public class RemoveFavoriteCommandHandler : IRequestHandler<RemoveFavoriteCommand, bool>
{
    private readonly IApplicationDbContext _context;

    public RemoveFavoriteCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(RemoveFavoriteCommand request, CancellationToken cancellationToken)
    {
        var favorite = await _context.UserFavoriteTrips
            .FirstOrDefaultAsync(f => f.UserID == request.UserId && f.TravelPlanID == request.TravelPlanID, cancellationToken);

        if (favorite == null)
        {
            throw new InvalidOperationException("Favorite not found.");
        }

        _context.UserFavoriteTrips.Remove(favorite);
        await _context.SaveChangesAsync(cancellationToken);

        return true;
    }
}

