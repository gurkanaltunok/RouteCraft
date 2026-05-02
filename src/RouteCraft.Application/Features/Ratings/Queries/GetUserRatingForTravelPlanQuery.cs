using MediatR;
using RouteCraft.Application.DTOs;

namespace RouteCraft.Application.Features.Ratings.Queries;

public class GetUserRatingForTravelPlanQuery : IRequest<TravelPlanRatingDto?>
{
    public int TravelPlanID { get; set; }
    public string UserId { get; set; } = string.Empty;
}

