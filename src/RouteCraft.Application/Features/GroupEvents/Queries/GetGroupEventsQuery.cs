using MediatR;
using RouteCraft.Application.DTOs;

namespace RouteCraft.Application.Features.GroupEvents.Queries;

public class GetGroupEventsQuery : IRequest<List<GroupEventDto>>
{
    public int GroupID { get; set; }
    public string? UserId { get; set; } // To check if user is participating
}

