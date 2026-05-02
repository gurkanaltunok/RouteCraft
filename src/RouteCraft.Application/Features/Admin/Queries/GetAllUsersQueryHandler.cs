using MediatR;
using Microsoft.AspNetCore.Identity;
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
        // Ignore global query filter for AppUser (IsActive) to get all users including inactive ones
        var query = _context.Users.IgnoreQueryFilters().AsQueryable();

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

        // Get user roles
        var adminRole = await _context.Roles.FirstOrDefaultAsync(r => r.Name == "Admin", cancellationToken);
        var userRoles = new List<(string UserId, List<string> Roles)>();
        
        if (adminRole != null)
        {
            var adminUserRoles = await _context.Set<Microsoft.AspNetCore.Identity.IdentityUserRole<string>>()
                .Where(ur => ur.RoleId == adminRole.Id && userIds.Contains(ur.UserId))
                .Select(ur => ur.UserId)
                .ToListAsync(cancellationToken);

            foreach (var userId in userIds)
            {
                var roles = new List<string>();
                if (adminUserRoles.Contains(userId))
                {
                    roles.Add("Admin");
                }
                userRoles.Add((userId, roles));
            }
        }
        else
        {
            foreach (var userId in userIds)
            {
                userRoles.Add((userId, new List<string>()));
            }
        }

        return users.Select(u =>
        {
            var tpCount = travelPlanCounts.FirstOrDefault(tp => tp.UserId == u.Id)?.Count ?? 0;
            var commentCount = (commentCounts.FirstOrDefault(c => c.UserId == u.Id)?.Count ?? 0) +
                              (groupCommentCounts.FirstOrDefault(c => c.UserId == u.Id)?.Count ?? 0);
            var roles = userRoles.FirstOrDefault(ur => ur.UserId == u.Id).Roles;

            return new UserManagementDto
            {
                UserId = u.Id,
                UserName = u.UserName ?? string.Empty,
                Email = u.Email ?? string.Empty,
                IsActive = u.IsActive,
                EmailConfirmed = u.EmailConfirmed,
                CreatedAt = u.CreatedAt,
                TravelPlanCount = tpCount,
                CommentCount = commentCount,
                Roles = roles
            };
        }).ToList();
    }
}

