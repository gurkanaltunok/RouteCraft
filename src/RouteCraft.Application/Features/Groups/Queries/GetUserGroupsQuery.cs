using MediatR;
using RouteCraft.Application.DTOs;

namespace RouteCraft.Application.Features.Groups.Queries;

public class GetUserGroupsQuery : IRequest<List<GroupDto>>
{
    public string UserId { get; set; } = string.Empty;
}

