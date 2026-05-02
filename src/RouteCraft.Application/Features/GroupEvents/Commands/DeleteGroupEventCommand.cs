using MediatR;

namespace RouteCraft.Application.Features.GroupEvents.Commands;

public class DeleteGroupEventCommand : IRequest<bool>
{
    public int GroupEventID { get; set; }
    public string UserId { get; set; } = string.Empty;
}

