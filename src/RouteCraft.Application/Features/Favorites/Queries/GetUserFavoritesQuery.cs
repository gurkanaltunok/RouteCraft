using MediatR;
using RouteCraft.Application.DTOs;

namespace RouteCraft.Application.Features.Favorites.Queries;

public class GetUserFavoritesQuery : IRequest<List<UserFavoriteTripDto>>
{
    public string UserId { get; set; } = string.Empty;
}

