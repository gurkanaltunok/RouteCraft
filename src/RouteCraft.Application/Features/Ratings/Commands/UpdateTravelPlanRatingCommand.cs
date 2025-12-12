using MediatR;
using RouteCraft.Application.DTOs;

namespace RouteCraft.Application.Features.Ratings.Commands;

public class UpdateTravelPlanRatingCommand : IRequest<TravelPlanRatingDto>
{
    public int RatingID { get; set; }
    public int Stars { get; set; }
    public string UserId { get; set; } = string.Empty;
}

