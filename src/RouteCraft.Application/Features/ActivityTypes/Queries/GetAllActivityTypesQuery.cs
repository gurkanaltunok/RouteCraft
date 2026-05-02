using MediatR;
using RouteCraft.Application.DTOs;

namespace RouteCraft.Application.Features.ActivityTypes.Queries;

public class GetAllActivityTypesQuery : IRequest<List<ActivityTypeDto>>
{
}

