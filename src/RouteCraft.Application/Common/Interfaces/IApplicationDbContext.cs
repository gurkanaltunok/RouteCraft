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
    DbSet<GroupEvent> GroupEvents { get; }
    DbSet<GroupEventParticipant> GroupEventParticipants { get; }
    
    // Follow and Chat entities
    DbSet<UserFollow> UserFollows { get; }
    DbSet<ChatMessage> ChatMessages { get; }
    DbSet<GroupChat> GroupChats { get; }
    DbSet<PrivateChat> PrivateChats { get; }
    DbSet<GroupChatParticipant> GroupChatParticipants { get; }
    DbSet<Notification> Notifications { get; }
    
    // Identity User tablosu (Auth sisteminden geldi)
    DbSet<AppUser> Users { get; }
    
    // Identity Role tablosu (for admin filtering)
    DbSet<Role> Roles { get; }
    
    // Generic Set method for accessing Identity tables
    DbSet<TEntity> Set<TEntity>() where TEntity : class;

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}