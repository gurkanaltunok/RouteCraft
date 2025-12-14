using MediatR;
using Microsoft.EntityFrameworkCore;
using RouteCraft.Application.Common.Interfaces;

namespace RouteCraft.Application.Features.Favorites.Queries;

public class IsFavoriteQueryHandler : IRequestHandler<IsFavoriteQuery, bool>
{
    private readonly IApplicationDbContext _context;

    public IsFavoriteQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(IsFavoriteQuery request, CancellationToken cancellationToken)
    {
        var isFavorite = await _context.UserFavoriteTrips
            .AnyAsync(f => f.UserID == request.UserId && f.TravelPlanID == request.TravelPlanID, cancellationToken);

        return isFavorite;
    }
}

