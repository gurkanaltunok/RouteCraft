using MediatR;
using RouteCraft.Application.DTOs;

namespace RouteCraft.Application.Features.Comments.Commands;

public class CreateTravelPlanCommentCommand : IRequest<TravelPlanCommentDto>
{
    public string Text { get; set; } = string.Empty;
    public int TravelPlanID { get; set; }
    public string UserId { get; set; } = string.Empty; // Current user ID from JWT
}

