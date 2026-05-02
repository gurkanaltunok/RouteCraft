using MediatR;
using Microsoft.EntityFrameworkCore;
using RouteCraft.Application.Common.Interfaces;
using RouteCraft.Application.DTOs;

namespace RouteCraft.Application.Features.ActivityTypes.Queries;

public class GetAllActivityTypesQueryHandler : IRequestHandler<GetAllActivityTypesQuery, List<ActivityTypeDto>>
{
    private readonly IApplicationDbContext _context;

    public GetAllActivityTypesQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<ActivityTypeDto>> Handle(GetAllActivityTypesQuery request, CancellationToken cancellationToken)
    {
        var activityTypes = await _context.ActivityTypes
            .OrderBy(at => at.Name)
            .ToListAsync(cancellationToken);

        return activityTypes.Select(at => new ActivityTypeDto
        {
            ActivityTypeID = at.ActivityTypeID,
            Name = at.Name,
            Description = at.Description,
            IconUrl = at.IconUrl
        }).ToList();
    }
}

