using MediatR;
using Microsoft.EntityFrameworkCore;
using RouteCraft.Application.Common.Interfaces;
using RouteCraft.Application.DTOs;

namespace RouteCraft.Application.Features.GroupEvents.Queries;

public class GetGroupEventsQueryHandler : IRequestHandler<GetGroupEventsQuery, List<GroupEventDto>>
{
    private readonly IApplicationDbContext _context;

    public GetGroupEventsQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<GroupEventDto>> Handle(GetGroupEventsQuery request, CancellationToken cancellationToken)
    {
        var events = await _context.GroupEvents
            .Include(ge => ge.Group)
            .Include(ge => ge.TravelPlan)
            .Include(ge => ge.CreatedByUser)
            .Include(ge => ge.Participants)
            .Where(ge => ge.GroupID == request.GroupID && !ge.IsDeleted)
            .OrderBy(ge => ge.EventDate)
            .ToListAsync(cancellationToken);

        var eventIds = events.Select(e => e.GroupEventID).ToList();
        var userParticipatingEventIds = new HashSet<int>();

        if (!string.IsNullOrEmpty(request.UserId))
        {
            var participatingIds = await _context.GroupEventParticipants
                .Where(gep => eventIds.Contains(gep.GroupEventID) && 
                             gep.UserID == request.UserId && 
                             !gep.IsDeleted)
                .Select(gep => gep.GroupEventID)
                .ToListAsync(cancellationToken);
            userParticipatingEventIds = new HashSet<int>(participatingIds);
        }

        return events.Select(ge => new GroupEventDto
        {
            GroupEventID = ge.GroupEventID,
            GroupID = ge.GroupID,
            GroupName = ge.Group.Name,
            Title = ge.Title,
            Description = ge.Description,
            EventDate = ge.EventDate,
            EndDate = ge.EndDate,
            TravelPlanID = ge.TravelPlanID,
            TravelPlanTitle = ge.TravelPlan?.Title,
            TravelPlanDescription = ge.TravelPlan?.Description,
            TravelPlanCoverImageUrl = ge.TravelPlan?.CoverImageUrl,
            CurrentParticipants = ge.Participants.Count(p => !p.IsDeleted),
            CreatedByUserId = ge.CreatedByUserId,
            CreatedByUserName = ge.CreatedByUser.UserName ?? string.Empty,
            CreatedAt = ge.CreatedAt,
            IsUserParticipating = userParticipatingEventIds.Contains(ge.GroupEventID)
        }).ToList();
    }
}

