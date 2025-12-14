using MediatR;
using RouteCraft.Application.DTOs;

namespace RouteCraft.Application.Features.Ratings.Commands;

public class CreateTravelPlanRatingCommand : IRequest<TravelPlanRatingDto>
{
    public int TravelPlanID { get; set; }
    public int Stars { get; set; }
    public string UserId { get; set; } = string.Empty;
}

