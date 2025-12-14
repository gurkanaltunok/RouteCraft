using MediatR;

namespace RouteCraft.Application.Features.Ratings.Commands;

public class DeleteTravelPlanRatingCommand : IRequest<bool>
{
    public int RatingID { get; set; }
    public string UserId { get; set; } = string.Empty;
}

