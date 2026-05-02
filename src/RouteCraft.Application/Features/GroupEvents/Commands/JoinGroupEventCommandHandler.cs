using MediatR;
using Microsoft.EntityFrameworkCore;
using RouteCraft.Application.Common.Interfaces;
using RouteCraft.Domain.Entities;

namespace RouteCraft.Application.Features.GroupEvents.Commands;

public class JoinGroupEventCommandHandler : IRequestHandler<JoinGroupEventCommand, bool>
{
    private readonly IApplicationDbContext _context;

    public JoinGroupEventCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(JoinGroupEventCommand request, CancellationToken cancellationToken)
    {
        var groupEvent = await _context.GroupEvents
            .Include(ge => ge.Participants)
            .Include(ge => ge.Group)
            .ThenInclude(g => g.Members)
            .FirstOrDefaultAsync(ge => ge.GroupEventID == request.GroupEventID && !ge.IsDeleted, cancellationToken);

        if (groupEvent == null)
        {
            throw new InvalidOperationException("Event not found.");
        }

        // Check if event date has passed
        if (groupEvent.EventDate < DateTime.UtcNow)
        {
            throw new InvalidOperationException("Cannot join past events.");
        }

        // Check if user is a member of the group
        var isGroupMember = groupEvent.Group.Members.Any(m => m.UserID == request.UserId);
        if (!isGroupMember)
        {
            throw new InvalidOperationException("You must be a member of the group to join events.");
        }

        // Check if user is already participating (not deleted) - use direct query with IgnoreQueryFilters to be safe
        var isAlreadyParticipating = await _context.GroupEventParticipants
            .IgnoreQueryFilters()
            .AnyAsync(p => p.GroupEventID == request.GroupEventID && 
                          p.UserID == request.UserId && 
                          !p.IsDeleted, cancellationToken);
        if (isAlreadyParticipating)
        {
            return false; // Already participating
        }

        // Check if user previously participated but left (deleted record exists)
        // Use IgnoreQueryFilters to check for soft-deleted records
        var existingParticipant = await _context.GroupEventParticipants
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(p => p.GroupEventID == request.GroupEventID && 
                                     p.UserID == request.UserId && 
                                     p.IsDeleted, cancellationToken);

        if (existingParticipant != null)
        {
            // Restore the existing participant record
            existingParticipant.IsDeleted = false;
            existingParticipant.JoinedAt = DateTime.UtcNow; // Update join date
            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }

        // Create new participant record
        var participant = new GroupEventParticipant
        {
            GroupEventID = request.GroupEventID,
            UserID = request.UserId,
            JoinedAt = DateTime.UtcNow
        };

        _context.GroupEventParticipants.Add(participant);
        await _context.SaveChangesAsync(cancellationToken);

        return true;
    }
}

