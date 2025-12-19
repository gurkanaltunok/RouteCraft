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
        var pendingComments = await _context.TravelPlanComments
            .CountAsync(c => c.Status == CommentStatus.Pending && !c.IsDeleted, cancellationToken) +
            await _context.GroupComments
            .CountAsync(c => c.Status == CommentStatus.Pending && !c.IsDeleted, cancellationToken);

        var totalUsers = await _context.Users.CountAsync(cancellationToken);
        var activeUsers = await _context.Users.CountAsync(u => u.IsActive, cancellationToken);
        
        var totalRoutes = await _context.TravelPlans.CountAsync(tp => !tp.IsDeleted, cancellationToken);
        var totalGroups = await _context.Groups.CountAsync(g => !g.IsDeleted, cancellationToken);
        
        var totalComments = await _context.TravelPlanComments
            .CountAsync(c => !c.IsDeleted, cancellationToken) +
            await _context.GroupComments
            .CountAsync(c => !c.IsDeleted, cancellationToken);

        return new AdminStatsDto
        {
            PendingComments = pendingComments,
            TotalUsers = totalUsers,
            ActiveUsers = activeUsers,
            TotalRoutes = totalRoutes,
            TotalGroups = totalGroups,
            TotalComments = totalComments
        };
    }
}

