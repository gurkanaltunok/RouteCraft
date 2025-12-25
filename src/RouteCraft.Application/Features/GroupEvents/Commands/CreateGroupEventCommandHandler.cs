using MediatR;
using Microsoft.EntityFrameworkCore;
using RouteCraft.Application.Common.Interfaces;
using RouteCraft.Application.DTOs;
using RouteCraft.Domain.Entities;

namespace RouteCraft.Application.Features.GroupEvents.Commands;

public class CreateGroupEventCommandHandler : IRequestHandler<CreateGroupEventCommand, GroupEventDto>
{
    private readonly IApplicationDbContext _context;

    public CreateGroupEventCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<GroupEventDto> Handle(CreateGroupEventCommand request, CancellationToken cancellationToken)
    {
        // Verify group exists and user is a member
        var group = await _context.Groups
            .Include(g => g.Members)
            .FirstOrDefaultAsync(g => g.GroupID == request.CreateGroupEventDto.GroupID && !g.IsDeleted, cancellationToken);

        if (group == null)
        {
            throw new InvalidOperationException("Group not found.");
        }

        var isMember = group.Members.Any(m => m.UserID == request.UserId);
        if (!isMember)
        {
            throw new InvalidOperationException("You must be a member of the group to create events.");
        }

        // Only group creator (admin) can create events
        if (group.CreatorId != request.UserId)
        {
            throw new UnauthorizedAccessException("Only the group creator can create events.");
        }

        // Verify travel plan exists
        var travelPlan = await _context.TravelPlans
            .FirstOrDefaultAsync(tp => tp.TravelPlanID == request.CreateGroupEventDto.TravelPlanID && !tp.IsDeleted, cancellationToken);

        if (travelPlan == null)
        {
            throw new InvalidOperationException("Travel plan (route) not found.");
        }

        var groupEvent = new GroupEvent
        {
            GroupID = request.CreateGroupEventDto.GroupID,
            Title = request.CreateGroupEventDto.Title,
            Description = request.CreateGroupEventDto.Description,
            EventDate = request.CreateGroupEventDto.EventDate,
            EndDate = request.CreateGroupEventDto.EndDate,
            TravelPlanID = request.CreateGroupEventDto.TravelPlanID,
            CreatedByUserId = request.UserId,
            CreatedAt = DateTime.UtcNow
        };

        _context.GroupEvents.Add(groupEvent);
        await _context.SaveChangesAsync(cancellationToken);

        // Reload with related data for DTO
        groupEvent = await _context.GroupEvents
            .Include(ge => ge.Group)
            .Include(ge => ge.TravelPlan)
            .Include(ge => ge.CreatedByUser)
            .FirstOrDefaultAsync(ge => ge.GroupEventID == groupEvent.GroupEventID, cancellationToken);

        var participantCount = await _context.GroupEventParticipants
            .CountAsync(gep => gep.GroupEventID == groupEvent.GroupEventID, cancellationToken);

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
            IsUserParticipating = false
        };
    }
}

