using MediatR;
using Microsoft.EntityFrameworkCore;
using RouteCraft.Application.Common.Interfaces;
using RouteCraft.Application.DTOs;

namespace RouteCraft.Application.Features.Groups.Queries;

public class GetUserGroupsQueryHandler : IRequestHandler<GetUserGroupsQuery, List<GroupDto>>
{
    private readonly IApplicationDbContext _context;

    public GetUserGroupsQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<GroupDto>> Handle(GetUserGroupsQuery request, CancellationToken cancellationToken)
    {
        var userGroups = await _context.UserGroups
            .Where(ug => ug.UserID == request.UserId)
            .Include(ug => ug.Group)
            .ThenInclude(g => g.Creator)
            .Select(ug => ug.Group)
            .Where(g => !g.IsDeleted)
            .ToListAsync(cancellationToken);

        var groupDtos = new List<GroupDto>();

        foreach (var group in userGroups)
        {
            var memberCount = await _context.UserGroups
                .CountAsync(ug => ug.GroupID == group.GroupID, cancellationToken);

            groupDtos.Add(new GroupDto
            {
                GroupID = group.GroupID,
                Name = group.Name,
                Description = group.Description,
                IsPublic = group.IsPublic,
                CreatorId = group.CreatorId,
                CreatorName = group.Creator?.UserName ?? group.Creator?.Email,
                MemberCount = memberCount
            });
        }

        return groupDtos;
    }
}

