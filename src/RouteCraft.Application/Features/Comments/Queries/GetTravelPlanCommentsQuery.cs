using MediatR;
using RouteCraft.Application.DTOs;

namespace RouteCraft.Application.Features.Comments.Queries;

public class GetTravelPlanCommentsQuery : IRequest<List<TravelPlanCommentDto>>
{
    public int TravelPlanID { get; set; }
}

