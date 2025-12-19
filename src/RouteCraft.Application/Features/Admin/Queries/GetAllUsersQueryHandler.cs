using MediatR;
using Microsoft.EntityFrameworkCore;
using RouteCraft.Application.Common.Interfaces;
using RouteCraft.Application.DTOs;

namespace RouteCraft.Application.Features.Admin.Queries;

public class GetAllUsersQueryHandler : IRequestHandler<GetAllUsersQuery, List<UserManagementDto>>
{
    private readonly IApplicationDbContext _context;

    public GetAllUsersQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<UserManagementDto>> Handle(GetAllUsersQuery request, CancellationToken cancellationToken)
    {
        var query = _context.Users.AsQueryable();

        if (request.IsActive.HasValue)
        {
            query = query.Where(u => u.IsActive == request.IsActive.Value);
        }

        var users = await query
            .OrderByDescending(u => u.Id) // Simple ordering by ID
            .ToListAsync(cancellationToken);

        var userIds = users.Select(u => u.Id).ToList();

        // Get travel plan counts
        var travelPlanCounts = await _context.TravelPlans
            .Where(tp => userIds.Contains(tp.CreatorId) && !tp.IsDeleted)
            .GroupBy(tp => tp.CreatorId)
            .Select(g => new { UserId = g.Key, Count = g.Count() })
            .ToListAsync(cancellationToken);

        // Get comment counts
        var commentCounts = await _context.TravelPlanComments
            .Where(c => userIds.Contains(c.AuthorID) && !c.IsDeleted)
            .GroupBy(c => c.AuthorID)
            .Select(g => new { UserId = g.Key, Count = g.Count() })
            .ToListAsync(cancellationToken);

        var groupCommentCounts = await _context.GroupComments
            .Where(c => userIds.Contains(c.AuthorID) && !c.IsDeleted)
            .GroupBy(c => c.AuthorID)
            .Select(g => new { UserId = g.Key, Count = g.Count() })
            .ToListAsync(cancellationToken);

        return users.Select(u =>
        {
            var tpCount = travelPlanCounts.FirstOrDefault(tp => tp.UserId == u.Id)?.Count ?? 0;
            var commentCount = (commentCounts.FirstOrDefault(c => c.UserId == u.Id)?.Count ?? 0) +
                              (groupCommentCounts.FirstOrDefault(c => c.UserId == u.Id)?.Count ?? 0);

            return new UserManagementDto
            {
                UserId = u.Id,
                UserName = u.UserName ?? string.Empty,
                Email = u.Email ?? string.Empty,
                IsActive = u.IsActive,
                EmailConfirmed = u.EmailConfirmed,
                CreatedAt = null, // AppUser doesn't have CreatedAt property
                TravelPlanCount = tpCount,
                CommentCount = commentCount
            };
        }).ToList();
    }
}

