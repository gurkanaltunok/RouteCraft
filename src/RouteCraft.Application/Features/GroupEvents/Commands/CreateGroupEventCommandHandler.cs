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

        var groupEvent = new GroupEvent
        {
            GroupID = request.CreateGroupEventDto.GroupID,
            Title = request.CreateGroupEventDto.Title,
            Description = request.CreateGroupEventDto.Description,
            EventDate = request.CreateGroupEventDto.EventDate,
            EndDate = request.CreateGroupEventDto.EndDate,
            Location = request.CreateGroupEventDto.Location,
            Latitude = request.CreateGroupEventDto.Latitude,
            Longitude = request.CreateGroupEventDto.Longitude,
            MaxParticipants = request.CreateGroupEventDto.MaxParticipants,
            CreatedByUserId = request.UserId,
            CreatedAt = DateTime.UtcNow
        };

        _context.GroupEvents.Add(groupEvent);
        await _context.SaveChangesAsync(cancellationToken);

        // Reload with related data for DTO
        groupEvent = await _context.GroupEvents
            .Include(ge => ge.Group)
            .Include(ge => ge.CreatedByUser)
            .FirstOrDefaultAsync(ge => ge.GroupEventID == groupEvent.GroupEventID, cancellationToken);

        return new GroupEventDto
        {
            GroupEventID = groupEvent.GroupEventID,
            GroupID = groupEvent.GroupID,
            GroupName = groupEvent.Group.Name,
            Title = groupEvent.Title,
            Description = groupEvent.Description,
            EventDate = groupEvent.EventDate,
            EndDate = groupEvent.EndDate,
            Location = groupEvent.Location,
            Latitude = groupEvent.Latitude,
            Longitude = groupEvent.Longitude,
            MaxParticipants = groupEvent.MaxParticipants,
            CurrentParticipants = 0,
            CreatedByUserId = groupEvent.CreatedByUserId,
            CreatedByUserName = groupEvent.CreatedByUser.UserName ?? string.Empty,
            CreatedAt = groupEvent.CreatedAt,
            IsUserParticipating = false
        };
    }
}

