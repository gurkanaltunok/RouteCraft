using MediatR;
using RouteCraft.Application.DTOs;

namespace RouteCraft.Application.Features.Ratings.Queries;

public class GetTravelPlanRatingsQuery : IRequest<List<TravelPlanRatingDto>>
{
    public int TravelPlanID { get; set; }
}

