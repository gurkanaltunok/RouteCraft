using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using RouteCraft.Application.Common.Interfaces;
using RouteCraft.Application.DTOs.Follow;
using System.Linq;

namespace RouteCraft.Application.Features.Follow.Queries;

public class SearchUsersQueryHandler : IRequestHandler<SearchUsersQuery, List<UserProfileSummaryDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly ILogger<SearchUsersQueryHandler> _logger;

    public SearchUsersQueryHandler(IApplicationDbContext context, ILogger<SearchUsersQueryHandler> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<List<UserProfileSummaryDto>> Handle(SearchUsersQuery request, CancellationToken cancellationToken)
    {
        var searchTerm = request.SearchTerm.Trim();

        if (string.IsNullOrEmpty(searchTerm))
        {
            // Return empty if no search term
            return new List<UserProfileSummaryDto>();
        }

        _logger.LogInformation("Searching users with term: {SearchTerm}", searchTerm);

        // Get total user count for debugging
        var totalUsers = await _context.Users.CountAsync(u => u.IsActive, cancellationToken);
        _logger.LogInformation("Total active users in database: {Count}", totalUsers);

        // Get all active users for debugging
        var allActiveUsers = await _context.Users
            .Where(u => u.IsActive)
            .Select(u => new { u.Id, u.UserName, u.Email })
            .Take(10)
            .ToListAsync(cancellationToken);
        _logger.LogInformation("Sample active users: {Users}", string.Join(", ", allActiveUsers.Select(u => $"{u.UserName} ({u.Email})")));

        // Get admin user IDs to exclude them from search results
        var adminUserIds = new List<string>();
        var adminRole = await _context.Roles.FirstOrDefaultAsync(r => r.Name == "Admin", cancellationToken);
        
        if (adminRole != null)
        {
            adminUserIds = await _context.Set<IdentityUserRole<string>>()
                .Where(ur => ur.RoleId == adminRole.Id)
                .Select(ur => ur.UserId)
                .ToListAsync(cancellationToken);
        }

        // Try multiple search approaches for better compatibility
        // Exclude admin users from search results
        var users = await _context.Users
            .Where(u => u.IsActive && 
                   !adminUserIds.Contains(u.Id) &&
                   ((u.UserName != null && (u.UserName.Contains(searchTerm) || u.UserName.ToLower().Contains(searchTerm.ToLower()))) ||
                    (u.Email != null && (u.Email.Contains(searchTerm) || u.Email.ToLower().Contains(searchTerm.ToLower())))))
            .OrderBy(u => u.UserName)
            .Skip(request.Skip)
            .Take(request.Take)
            .ToListAsync(cancellationToken);

        _logger.LogInformation("Found {Count} users matching search term: {SearchTerm}. User IDs: {UserIds}", 
            users.Count, searchTerm, string.Join(", ", users.Select(u => $"{u.UserName} ({u.Id})")));

        // Get follower/following counts for each user
        var userIds = users.Select(u => u.Id).ToList();
        
        var followerCounts = await _context.UserFollows
            .Where(uf => userIds.Contains(uf.FollowingId))
            .GroupBy(uf => uf.FollowingId)
            .Select(g => new { UserId = g.Key, Count = g.Count() })
            .ToListAsync(cancellationToken);

        var followingCounts = await _context.UserFollows
            .Where(uf => userIds.Contains(uf.FollowerId))
            .GroupBy(uf => uf.FollowerId)
            .Select(g => new { UserId = g.Key, Count = g.Count() })
            .ToListAsync(cancellationToken);

        var travelPlanCounts = await _context.TravelPlans
            .Where(tp => userIds.Contains(tp.CreatorId) && !tp.IsDeleted)
            .GroupBy(tp => tp.CreatorId)
            .Select(g => new { UserId = g.Key, Count = g.Count() })
            .ToListAsync(cancellationToken);

        // Get follow relationships if current user is provided
        var isFollowingMap = new Dictionary<string, bool>();
        var isFollowedByMap = new Dictionary<string, bool>();
        
        if (!string.IsNullOrEmpty(request.CurrentUserId) && userIds.Any())
        {
            var followRelationships = await _context.UserFollows
                .Where(uf => (uf.FollowerId == request.CurrentUserId && userIds.Contains(uf.FollowingId)) ||
                             (uf.FollowingId == request.CurrentUserId && userIds.Contains(uf.FollowerId)))
                .ToListAsync(cancellationToken);
            
            foreach (var relationship in followRelationships)
            {
                if (relationship.FollowerId == request.CurrentUserId)
                {
                    isFollowingMap[relationship.FollowingId] = true;
                }
                if (relationship.FollowingId == request.CurrentUserId)
                {
                    isFollowedByMap[relationship.FollowerId] = true;
                }
            }
        }

        // Map to DTOs - Email arama sonuçlarında gösterilmiyor (gizlilik)
        var result = users.Select(u => new UserProfileSummaryDto
        {
            UserId = u.Id,
            UserName = u.UserName ?? "",
            Email = null, // Email başka kullanıcılara gösterilmez
            ProfileImageUrl = u.ProfileImageUrl,
            Bio = u.Bio,
            FollowerCount = followerCounts.FirstOrDefault(fc => fc.UserId == u.Id)?.Count ?? 0,
            FollowingCount = followingCounts.FirstOrDefault(fc => fc.UserId == u.Id)?.Count ?? 0,
            TravelPlanCount = travelPlanCounts.FirstOrDefault(tc => tc.UserId == u.Id)?.Count ?? 0,
            IsFollowing = isFollowingMap.ContainsKey(u.Id) && isFollowingMap[u.Id],
            IsFollowedBy = isFollowedByMap.ContainsKey(u.Id) && isFollowedByMap[u.Id],
            CreatedAt = u.CreatedAt
        }).ToList();

        return result;
    }
}

