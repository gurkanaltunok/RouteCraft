using MediatR;
using RouteCraft.Application.DTOs;

namespace RouteCraft.Application.Features.Favorites.Commands;

public class AddFavoriteCommand : IRequest<UserFavoriteTripDto>
{
    public int TravelPlanID { get; set; }
    public string UserId { get; set; } = string.Empty;
}

