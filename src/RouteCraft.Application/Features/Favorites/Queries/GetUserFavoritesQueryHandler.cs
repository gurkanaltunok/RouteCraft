using MediatR;
using Microsoft.EntityFrameworkCore;
using RouteCraft.Application.Common.Interfaces;
using RouteCraft.Application.DTOs;

namespace RouteCraft.Application.Features.Favorites.Queries;

public class GetUserFavoritesQueryHandler : IRequestHandler<GetUserFavoritesQuery, List<UserFavoriteTripDto>>
{
    private readonly IApplicationDbContext _context;

    public GetUserFavoritesQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<UserFavoriteTripDto>> Handle(GetUserFavoritesQuery request, CancellationToken cancellationToken)
    {
        var favorites = await _context.UserFavoriteTrips
            .Where(f => f.UserID == request.UserId)
            .Include(f => f.TravelPlan)
            .OrderByDescending(f => f.FavoritedAt)
            .Select(f => new UserFavoriteTripDto
            {
                UserID = f.UserID,
                TravelPlanID = f.TravelPlanID,
                FavoritedAt = f.FavoritedAt,
                TravelPlanTitle = f.TravelPlan.Title
            })
            .ToListAsync(cancellationToken);

        return favorites;
    }
}

