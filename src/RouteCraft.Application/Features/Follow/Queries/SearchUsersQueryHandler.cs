using MediatR;
using Microsoft.EntityFrameworkCore;
using RouteCraft.Application.Common.Interfaces;
using RouteCraft.Application.DTOs.Follow;

namespace RouteCraft.Application.Features.Follow.Queries;

public class SearchUsersQueryHandler : IRequestHandler<SearchUsersQuery, List<UserProfileSummaryDto>>
{
    private readonly IApplicationDbContext _context;

    public SearchUsersQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<UserProfileSummaryDto>> Handle(SearchUsersQuery request, CancellationToken cancellationToken)
    {
        var searchTerm = request.SearchTerm.ToLower().Trim();

        if (string.IsNullOrEmpty(searchTerm))
        {
            // Return empty if no search term
            return new List<UserProfileSummaryDto>();
        }

        var users = await _context.Users
            .Where(u => (u.UserName != null && u.UserName.ToLower().Contains(searchTerm)) ||
                       (u.Email != null && u.Email.ToLower().Contains(searchTerm)))
            .Where(u => u.IsActive) // Only active users
            .Skip(request.Skip)
            .Take(request.Take)
            .Select(u => new UserProfileSummaryDto
            {
                UserId = u.Id,
                UserName = u.UserName ?? "",
                Email = u.Email ?? "",
                ProfileImageUrl = u.ProfileImageUrl,
                Bio = u.Bio,
                FollowerCount = u.Followers.Count(),
                FollowingCount = u.Following.Count(),
                TravelPlanCount = 0, // Can be calculated if needed
                IsFollowing = false, // Will be set later if needed
                IsFollowedBy = false // Will be set later if needed
            })
            .ToListAsync(cancellationToken);

        return users;
    }
}

