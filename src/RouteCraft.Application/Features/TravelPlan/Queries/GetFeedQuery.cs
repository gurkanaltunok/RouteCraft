using MediatR;
using RouteCraft.Application.DTOs.TravelPlan;

namespace RouteCraft.Application.Features.TravelPlan.Queries;

public class GetFeedQuery : IRequest<List<TravelPlanDto>>
{
    public string UserId { get; set; } = string.Empty;
    public int Skip { get; set; } = 0;
    public int Take { get; set; } = 20;
}

