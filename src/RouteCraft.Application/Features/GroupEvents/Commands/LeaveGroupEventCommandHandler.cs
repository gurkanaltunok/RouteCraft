using MediatR;
using Microsoft.EntityFrameworkCore;
using RouteCraft.Application.Common.Interfaces;

namespace RouteCraft.Application.Features.GroupEvents.Commands;

public class LeaveGroupEventCommandHandler : IRequestHandler<LeaveGroupEventCommand, bool>
{
    private readonly IApplicationDbContext _context;

    public LeaveGroupEventCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(LeaveGroupEventCommand request, CancellationToken cancellationToken)
    {
        var participant = await _context.GroupEventParticipants
            .FirstOrDefaultAsync(gep => gep.GroupEventID == request.GroupEventID && 
                                       gep.UserID == request.UserId && 
                                       !gep.IsDeleted, cancellationToken);

        if (participant == null)
        {
            return false; // Not participating
        }

        participant.IsDeleted = true;
        await _context.SaveChangesAsync(cancellationToken);

        return true;
    }
}

