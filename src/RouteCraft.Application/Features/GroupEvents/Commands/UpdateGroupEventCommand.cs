using MediatR;
using RouteCraft.Application.DTOs;

namespace RouteCraft.Application.Features.GroupEvents.Commands;

public class UpdateGroupEventCommand : IRequest<GroupEventDto>
{
    public int GroupEventID { get; set; }
    public CreateGroupEventDto UpdateGroupEventDto { get; set; } = null!;
    public string UserId { get; set; } = string.Empty;
}

