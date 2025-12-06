using Microsoft.EntityFrameworkCore;
using RouteCraft.Domain.Entities;

namespace RouteCraft.Application.Common.Interfaces;

public interface IApplicationDbContext
{
    // --- Main Dalından Gelenler (Travel & Core Modülleri) ---
    DbSet<TravelPlan> TravelPlans { get; }
    DbSet<DailyPlan> DailyPlans { get; }
    DbSet<Activity> Activities { get; }
    DbSet<TravelPlanRating> TravelPlanRatings { get; }
    DbSet<TravelPlanComment> TravelPlanComments { get; }
    DbSet<UserFavoriteTrip> UserFavoriteTrips { get; }
    
    // --- Ortak ve Senin Modülün (Community Module) ---
    DbSet<ActivityType> ActivityTypes { get; }
    
    // Senin eklediğin Community tabloları
    DbSet<Group> Groups { get; }
    DbSet<UserGroup> UserGroups { get; }
    DbSet<GroupComment> GroupComments { get; }
    
    // Identity User tablosu (Auth sisteminden geldi)
    DbSet<AppUser> Users { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}