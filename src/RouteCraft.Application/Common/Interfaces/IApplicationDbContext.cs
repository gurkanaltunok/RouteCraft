using Microsoft.EntityFrameworkCore;
using RouteCraft.Domain.Entities;

namespace RouteCraft.Application.Common.Interfaces;

/// <summary>
/// Interface for ApplicationDbContext to be used in Application layer
/// </summary>
public interface IApplicationDbContext
{
    DbSet<TravelPlan> TravelPlans { get; }
    DbSet<DailyPlan> DailyPlans { get; }
    DbSet<Activity> Activities { get; }
    DbSet<TravelPlanRating> TravelPlanRatings { get; }
    DbSet<TravelPlanComment> TravelPlanComments { get; }
    DbSet<UserFavoriteTrip> UserFavoriteTrips { get; }
    DbSet<ActivityType> ActivityTypes { get; }
    DbSet<Group> Groups { get; }
    DbSet<UserGroup> UserGroups { get; }
    DbSet<GroupComment> GroupComments { get; }
    DbSet<AppUser> Users { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}

