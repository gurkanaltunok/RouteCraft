using MediatR;

namespace RouteCraft.Application.Features.Favorites.Queries;

public class IsFavoriteQuery : IRequest<bool>
{
    public int TravelPlanID { get; set; }
    public string UserId { get; set; } = string.Empty;
}

