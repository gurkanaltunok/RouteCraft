using MediatR;
using Microsoft.EntityFrameworkCore;
using RouteCraft.Application.Common.Interfaces;

namespace RouteCraft.Application.Features.GroupEvents.Commands;

public class DeleteGroupEventCommandHandler : IRequestHandler<DeleteGroupEventCommand, bool>
{
    private readonly IApplicationDbContext _context;

    public DeleteGroupEventCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(DeleteGroupEventCommand request, CancellationToken cancellationToken)
    {
        var groupEvent = await _context.GroupEvents
            .FirstOrDefaultAsync(ge => ge.GroupEventID == request.GroupEventID && !ge.IsDeleted, cancellationToken);

        if (groupEvent == null)
        {
            throw new InvalidOperationException("Event not found.");
        }

        // Only creator can delete the event
        if (groupEvent.CreatedByUserId != request.UserId)
        {
            throw new UnauthorizedAccessException("You can only delete events you created.");
        }

        // Soft delete
        groupEvent.IsDeleted = true;
        await _context.SaveChangesAsync(cancellationToken);

        return true;
    }
}

