using MediatR;
using RouteCraft.Application.DTOs;

namespace RouteCraft.Application.Features.Admin.Queries;

public class GetAdminStatsQuery : IRequest<AdminStatsDto>
{
}

