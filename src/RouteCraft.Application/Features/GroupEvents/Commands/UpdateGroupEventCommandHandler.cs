using MediatR;
using Microsoft.EntityFrameworkCore;
using RouteCraft.Application.Common.Interfaces;
using RouteCraft.Application.DTOs;
using RouteCraft.Domain.Entities;

namespace RouteCraft.Application.Features.GroupEvents.Commands;

public class UpdateGroupEventCommandHandler : IRequestHandler<UpdateGroupEventCommand, GroupEventDto>
{
    private readonly IApplicationDbContext _context;

    public UpdateGroupEventCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<GroupEventDto> Handle(UpdateGroupEventCommand request, CancellationToken cancellationToken)
    {
        var groupEvent = await _context.GroupEvents
            .Include(ge => ge.Group)
            .Include(ge => ge.TravelPlan)
            .Include(ge => ge.CreatedByUser)
            .FirstOrDefaultAsync(ge => ge.GroupEventID == request.GroupEventID && !ge.IsDeleted, cancellationToken);

        if (groupEvent == null)
        {
            throw new InvalidOperationException("Event not found.");
        }

        // Only creator can update the event
        if (groupEvent.CreatedByUserId != request.UserId)
        {
            throw new UnauthorizedAccessException("You can only update events you created.");
        }

        // Verify travel plan exists
        var travelPlan = await _context.TravelPlans
            .FirstOrDefaultAsync(tp => tp.TravelPlanID == request.UpdateGroupEventDto.TravelPlanID && !tp.IsDeleted, cancellationToken);

        if (travelPlan == null)
        {
            throw new InvalidOperationException("Travel plan (route) not found.");
        }

        // Update event properties
        groupEvent.Title = request.UpdateGroupEventDto.Title;
        groupEvent.Description = request.UpdateGroupEventDto.Description;
        groupEvent.EventDate = request.UpdateGroupEventDto.EventDate;
        groupEvent.EndDate = request.UpdateGroupEventDto.EndDate;
        groupEvent.TravelPlanID = request.UpdateGroupEventDto.TravelPlanID;

        await _context.SaveChangesAsync(cancellationToken);

        // Reload with related data for DTO
        groupEvent = await _context.GroupEvents
            .Include(ge => ge.Group)
            .Include(ge => ge.TravelPlan)
            .Include(ge => ge.CreatedByUser)
            .Include(ge => ge.Participants)
            .FirstOrDefaultAsync(ge => ge.GroupEventID == groupEvent.GroupEventID, cancellationToken);

        var participantCount = await _context.GroupEventParticipants
            .CountAsync(gep => gep.GroupEventID == groupEvent.GroupEventID && !gep.IsDeleted, cancellationToken);

        return new GroupEventDto
        {
            GroupEventID = groupEvent.GroupEventID,
            GroupID = groupEvent.GroupID,
            GroupName = groupEvent.Group.Name,
            Title = groupEvent.Title,
            Description = groupEvent.Description,
            EventDate = groupEvent.EventDate,
            EndDate = groupEvent.EndDate,
            TravelPlanID = groupEvent.TravelPlanID,
            TravelPlanTitle = groupEvent.TravelPlan.Title,
            TravelPlanDescription = groupEvent.TravelPlan.Description,
            TravelPlanCoverImageUrl = groupEvent.TravelPlan.CoverImageUrl,
            CurrentParticipants = participantCount,
            CreatedByUserId = groupEvent.CreatedByUserId,
            CreatedByUserName = groupEvent.CreatedByUser.UserName ?? string.Empty,
            CreatedAt = groupEvent.CreatedAt,
            IsUserParticipating = false // This should be set by the query handler
        };
    }
}

