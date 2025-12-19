using MediatR;
using RouteCraft.Application.DTOs;

namespace RouteCraft.Application.Features.GroupEvents.Commands;

public class CreateGroupEventCommand : IRequest<GroupEventDto>
{
    public CreateGroupEventDto CreateGroupEventDto { get; set; } = null!;
    public string UserId { get; set; } = string.Empty;
}

