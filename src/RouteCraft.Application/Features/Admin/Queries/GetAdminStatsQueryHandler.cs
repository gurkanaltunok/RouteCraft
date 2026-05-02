using MediatR;
using Microsoft.EntityFrameworkCore;
using RouteCraft.Application.Common.Interfaces;
using RouteCraft.Application.DTOs;
using RouteCraft.Domain.Enums;

namespace RouteCraft.Application.Features.Admin.Queries;

public class GetAdminStatsQueryHandler : IRequestHandler<GetAdminStatsQuery, AdminStatsDto>
{
    private readonly IApplicationDbContext _context;

    public GetAdminStatsQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<AdminStatsDto> Handle(GetAdminStatsQuery request, CancellationToken cancellationToken)
    {
        // Use IgnoreQueryFilters to count all comments regardless of status (global filter only shows Approved)
        var pendingComments = await _context.TravelPlanComments
            .IgnoreQueryFilters()
            .CountAsync(c => c.Status == CommentStatus.Pending && !c.IsDeleted, cancellationToken) +
            await _context.GroupComments
            .IgnoreQueryFilters()
            .CountAsync(c => c.Status == CommentStatus.Pending && !c.IsDeleted, cancellationToken);

        var approvedComments = await _context.TravelPlanComments
            .IgnoreQueryFilters()
            .CountAsync(c => c.Status == CommentStatus.Approved && !c.IsDeleted, cancellationToken) +
            await _context.GroupComments
            .IgnoreQueryFilters()
            .CountAsync(c => c.Status == CommentStatus.Approved && !c.IsDeleted, cancellationToken);

        var rejectedComments = await _context.TravelPlanComments
            .IgnoreQueryFilters()
            .CountAsync(c => c.Status == CommentStatus.Rejected && !c.IsDeleted, cancellationToken) +
            await _context.GroupComments
            .IgnoreQueryFilters()
            .CountAsync(c => c.Status == CommentStatus.Rejected && !c.IsDeleted, cancellationToken);

        var totalUsers = await _context.Users.CountAsync(cancellationToken);
        var activeUsers = await _context.Users.CountAsync(u => u.IsActive, cancellationToken);
        var verifiedUsers = await _context.Users.CountAsync(u => u.EmailConfirmed, cancellationToken);
        var inactiveUsers = totalUsers - activeUsers;
        
        var totalRoutes = await _context.TravelPlans.CountAsync(tp => !tp.IsDeleted, cancellationToken);
        var tripRoutes = await _context.TravelPlans.CountAsync(tp => !tp.IsDeleted && tp.Type == RouteType.Trip, cancellationToken);
        var hikingRoutes = await _context.TravelPlans.CountAsync(tp => !tp.IsDeleted && tp.Type == RouteType.Hike, cancellationToken);
        
        var totalGroups = await _context.Groups.CountAsync(g => !g.IsDeleted, cancellationToken);
        var totalGroupMembers = await _context.UserGroups.CountAsync(cancellationToken);
        
        // Use IgnoreQueryFilters to count all comments regardless of status
        var totalComments = await _context.TravelPlanComments
            .IgnoreQueryFilters()
            .CountAsync(c => !c.IsDeleted, cancellationToken) +
            await _context.GroupComments
            .IgnoreQueryFilters()
            .CountAsync(c => !c.IsDeleted, cancellationToken);

        var totalRatings = await _context.TravelPlanRatings
            .CountAsync(r => !r.IsDeleted, cancellationToken);

        var averageRating = await _context.TravelPlanRatings
            .Where(r => !r.IsDeleted)
            .AverageAsync(r => (decimal?)r.Stars, cancellationToken) ?? 0m;

        return new AdminStatsDto
        {
            PendingComments = pendingComments,
            TotalUsers = totalUsers,
            ActiveUsers = activeUsers,
            InactiveUsers = inactiveUsers,
            VerifiedUsers = verifiedUsers,
            TotalRoutes = totalRoutes,
            TripRoutes = tripRoutes,
            HikingRoutes = hikingRoutes,
            TotalGroups = totalGroups,
            TotalGroupMembers = totalGroupMembers,
            TotalComments = totalComments,
            ApprovedComments = approvedComments,
            RejectedComments = rejectedComments,
            TotalRatings = totalRatings,
            AverageRating = averageRating
        };
    }
}

