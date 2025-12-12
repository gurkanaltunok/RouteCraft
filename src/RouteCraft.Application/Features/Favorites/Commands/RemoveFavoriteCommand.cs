using MediatR;

namespace RouteCraft.Application.Features.Favorites.Commands;

public class RemoveFavoriteCommand : IRequest<bool>
{
    public int TravelPlanID { get; set; }
    public string UserId { get; set; } = string.Empty;
}

