using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using RouteCraft.Application.Common.Interfaces;
using RouteCraft.Domain.Entities;
using RouteCraft.Domain.Enums;

namespace RouteCraft.Infrastructure.Persistence;

// Using IdentityDbContext with our custom User and Role classes
// <AppUser, Role, string> -> User, Role, Primary Key Type of User/Role
public class ApplicationDbContext : IdentityDbContext<AppUser, Role, string>, IApplicationDbContext
{
    // 1. Declare DbSet Properties for ALL entities
    public DbSet<TravelPlan> TravelPlans { get; set; } = default!;
    public DbSet<DailyPlan> DailyPlans { get; set; } = default!;
    public DbSet<Activity> Activities { get; set; } = default!;
    public DbSet<TravelPlanRating> TravelPlanRatings { get; set; } = default!;
    public DbSet<TravelPlanComment> TravelPlanComments { get; set; } = default!;
    public DbSet<UserFavoriteTrip> UserFavoriteTrips { get; set; } = default!;
    public DbSet<ActivityType> ActivityTypes { get; set; } = default!;
    public DbSet<Group> Groups { get; set; } = default!;
    public DbSet<UserGroup> UserGroups { get; set; } = default!;
    public DbSet<GroupComment> GroupComments { get; set; } = default!;
    public DbSet<GroupEvent> GroupEvents { get; set; } = default!;
    public DbSet<GroupEventParticipant> GroupEventParticipants { get; set; } = default!;
    
    // Follow and Chat entities
    public DbSet<UserFollow> UserFollows { get; set; } = default!;
    public DbSet<ChatMessage> ChatMessages { get; set; } = default!;
    public DbSet<GroupChat> GroupChats { get; set; } = default!;
    public DbSet<PrivateChat> PrivateChats { get; set; } = default!;
    public DbSet<GroupChatParticipant> GroupChatParticipants { get; set; } = default!;
    public DbSet<Notification> Notifications { get; set; } = default!;

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder); // This MUST be called for Identity to work

        // --- 2. Configure Identity Table Names ---
        builder.Entity<AppUser>(entity => { entity.ToTable(name: "Users"); });
        builder.Entity<Role>(entity => { entity.ToTable(name: "Roles"); });
        builder.Entity<IdentityUserRole<string>>(entity => { entity.ToTable("UserRoles"); });
        builder.Entity<IdentityUserClaim<string>>(entity => { entity.ToTable("UserClaims"); });
        builder.Entity<IdentityUserLogin<string>>(entity => { entity.ToTable("UserLogins"); });
        builder.Entity<IdentityRoleClaim<string>>(entity => { entity.ToTable("RoleClaims"); });
        builder.Entity<IdentityUserToken<string>>(entity => { entity.ToTable("UserTokens"); });

        // --- 3. Define Primary Keys for Junction Tables ---

        // UserFavoriteTrips (Many-to-Many)
        builder.Entity<UserFavoriteTrip>(entity =>
        {
            entity.HasKey(e => new { e.UserID, e.TravelPlanID });
            
            // Define FKs for clarity and cascade behavior
            entity.HasOne(uft => uft.User)
                  .WithMany(u => u.FavoriteTrips)
                  .HasForeignKey(uft => uft.UserID)
                  .OnDelete(DeleteBehavior.Restrict); // Prevent user deletion if favorites exist
            
            entity.HasOne(uft => uft.TravelPlan)
                  .WithMany(tp => tp.FavoritedBy)
                  .HasForeignKey(uft => uft.TravelPlanID)
                  .OnDelete(DeleteBehavior.Cascade); // If plan is deleted, remove favorites
        });

        // UserGroups (Many-to-Many)
        builder.Entity<UserGroup>(entity =>
        {
            entity.HasKey(e => new { e.UserID, e.GroupID });
            
            entity.HasOne(ug => ug.User)
                  .WithMany(u => u.Groups)
                  .HasForeignKey(ug => ug.UserID)
                  .OnDelete(DeleteBehavior.Restrict);
            
            entity.HasOne(ug => ug.Group)
                  .WithMany(g => g.Members)
                  .HasForeignKey(ug => ug.GroupID)
                  .OnDelete(DeleteBehavior.Cascade); // If group is deleted, remove memberships
        });

        // --- 4. Configure Other Relationships ---

        // TravelPlan -> Creator (AppUser)
        builder.Entity<TravelPlan>()
            .HasOne(tp => tp.Creator)
            .WithMany(u => u.CreatedTravelPlans)
            .HasForeignKey(tp => tp.CreatorId)
            .OnDelete(DeleteBehavior.Restrict);

        // DailyPlan -> TravelPlan
        builder.Entity<DailyPlan>()
            .HasOne(dp => dp.TravelPlan)
            .WithMany(tp => tp.DailyPlans)
            .HasForeignKey(dp => dp.TravelPlanID)
            .OnDelete(DeleteBehavior.Cascade);

        // Activity -> DailyPlan
        builder.Entity<Activity>()
            .HasOne(a => a.DailyPlan)
            .WithMany(dp => dp.Activities)
            .HasForeignKey(a => a.DailyPlanID)
            .OnDelete(DeleteBehavior.Cascade);

        // TravelPlanRating -> User
        builder.Entity<TravelPlanRating>()
            .HasOne(r => r.User)
            .WithMany(u => u.Ratings)
            .HasForeignKey(r => r.UserID)
            .OnDelete(DeleteBehavior.Restrict);

        // TravelPlanRating -> TravelPlan
        builder.Entity<TravelPlanRating>()
            .HasOne(r => r.TravelPlan)
            .WithMany(tp => tp.Ratings)
            .HasForeignKey(r => r.TravelPlanID)
            .OnDelete(DeleteBehavior.Cascade);

        // TravelPlanComment -> Author (AppUser)
        builder.Entity<TravelPlanComment>()
            .HasOne(c => c.Author)
            .WithMany(u => u.TravelPlanComments)
            .HasForeignKey(c => c.AuthorID)
            .OnDelete(DeleteBehavior.Restrict);

        // TravelPlanComment -> TravelPlan
        builder.Entity<TravelPlanComment>()
            .HasOne(c => c.TravelPlan)
            .WithMany(tp => tp.Comments)
            .HasForeignKey(c => c.TravelPlanID)
            .OnDelete(DeleteBehavior.Cascade);

        // Group -> ActivityType
        builder.Entity<Group>()
            .HasOne(g => g.ActivityType)
            .WithMany(at => at.Groups)
            .HasForeignKey(g => g.ActivityTypeID)
            .OnDelete(DeleteBehavior.Restrict);

        // GroupComment -> Author (AppUser)
        builder.Entity<GroupComment>()
            .HasOne(gc => gc.Author)
            .WithMany(u => u.GroupComments)
            .HasForeignKey(gc => gc.AuthorID)
            .OnDelete(DeleteBehavior.Restrict);

        // GroupComment -> Group
        builder.Entity<GroupComment>()
            .HasOne(gc => gc.Group)
            .WithMany(g => g.Comments)
            .HasForeignKey(gc => gc.GroupID)
            .OnDelete(DeleteBehavior.Cascade);

        // --- 5. Configure Primary Keys (if not following convention) ---
        
        builder.Entity<TravelPlanComment>()
            .HasKey(c => c.CommentID);
            
        builder.Entity<GroupComment>()
            .HasKey(gc => gc.GroupCommentID);
            
        builder.Entity<TravelPlanRating>()
            .HasKey(r => r.RatingID);

        // --- 5.1. Implement Unique Constraints ---

        // TravelPlanRatings: A user can only rate a specific travel plan once.
        builder.Entity<TravelPlanRating>(entity =>
        {
            entity.HasIndex(e => new { e.UserID, e.TravelPlanID }).IsUnique();
        });

        // ActivityTypes: Ensure activity type names are unique.
        builder.Entity<ActivityType>(entity =>
        {
            entity.HasIndex(e => e.Name).IsUnique();
        });

        // Groups: Ensure group names are unique.
        builder.Entity<Group>(entity =>
        {
            entity.HasIndex(e => e.Name).IsUnique();
        });

        // --- 6. Configure Decimal Precision for AverageRating ---
        builder.Entity<TravelPlan>()
            .Property(tp => tp.AverageRating)
            .HasPrecision(3, 2);

        // --- 6.5. Configure Geometry Properties (NetTopologySuite) ---
        builder.Entity<TravelPlan>()
            .Property(tp => tp.RoutePath)
            .HasColumnType("geography");

        builder.Entity<Activity>()
            .Property(a => a.Location)
            .HasColumnType("geography");

        // --- 7. Apply Global Query Filters (Soft Delete & Comment Status) ---

        // Filter out soft-deleted users
        builder.Entity<AppUser>().HasQueryFilter(u => u.IsActive);

        // Filter out soft-deleted travel plans
        builder.Entity<TravelPlan>().HasQueryFilter(tp => !tp.IsDeleted);

        // Filter out soft-deleted groups
        builder.Entity<Group>().HasQueryFilter(g => !g.IsDeleted);

        // Filter out soft-deleted group events
        builder.Entity<GroupEvent>().HasQueryFilter(ge => !ge.IsDeleted);
        builder.Entity<GroupEventParticipant>().HasQueryFilter(gep => !gep.IsDeleted);

        // Filter out soft-deleted daily plans
        builder.Entity<DailyPlan>().HasQueryFilter(dp => !dp.IsDeleted);

        // Filter out soft-deleted activities
        builder.Entity<Activity>().HasQueryFilter(a => !a.IsDeleted);

        // Filter out soft-deleted ratings
        builder.Entity<TravelPlanRating>().HasQueryFilter(r => !r.IsDeleted);

        // Filter out pending, rejected, deleted comments (only show approved and not deleted)
        builder.Entity<TravelPlanComment>().HasQueryFilter(c => c.Status == CommentStatus.Approved && !c.IsDeleted);
        builder.Entity<GroupComment>().HasQueryFilter(gc => gc.Status == CommentStatus.Approved && !gc.IsDeleted);

        // --- 8. Configure Follow and Chat Relationships ---

        // UserFollow relationships
        builder.Entity<UserFollow>(entity =>
        {
            entity.HasKey(e => e.UserFollowID);
            
            // Unique constraint: A user can only follow another user once
            entity.HasIndex(e => new { e.FollowerId, e.FollowingId }).IsUnique();
            
            // Prevent self-follow
            entity.HasCheckConstraint("CK_UserFollow_NotSelf", "[FollowerId] != [FollowingId]");
            
            entity.HasOne(uf => uf.Follower)
                  .WithMany(u => u.Following)
                  .HasForeignKey(uf => uf.FollowerId)
                  .OnDelete(DeleteBehavior.Restrict);
            
            entity.HasOne(uf => uf.Following)
                  .WithMany(u => u.Followers)
                  .HasForeignKey(uf => uf.FollowingId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // ChatMessage relationships
        builder.Entity<ChatMessage>(entity =>
        {
            entity.HasKey(e => e.ChatMessageID);
            
            // Message must belong to either GroupChat or PrivateChat, not both
            entity.HasCheckConstraint("CK_ChatMessage_OneChatType", 
                "([GroupChatId] IS NULL AND [PrivateChatId] IS NOT NULL) OR ([GroupChatId] IS NOT NULL AND [PrivateChatId] IS NULL)");
            
            entity.HasOne(cm => cm.Sender)
                  .WithMany(u => u.SentMessages)
                  .HasForeignKey(cm => cm.SenderId)
                  .OnDelete(DeleteBehavior.Restrict);
            
            entity.HasOne(cm => cm.GroupChat)
                  .WithMany(gc => gc.Messages)
                  .HasForeignKey(cm => cm.GroupChatId)
                  .OnDelete(DeleteBehavior.Cascade);
            
            entity.HasOne(cm => cm.PrivateChat)
                  .WithMany(pc => pc.Messages)
                  .HasForeignKey(cm => cm.PrivateChatId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // GroupChat relationships
        builder.Entity<GroupChat>(entity =>
        {
            entity.HasKey(e => e.GroupChatID);
            
            entity.HasOne(gc => gc.Group)
                  .WithMany(g => g.GroupChats)
                  .HasForeignKey(gc => gc.GroupID)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // PrivateChat relationships
        builder.Entity<PrivateChat>(entity =>
        {
            entity.HasKey(e => e.PrivateChatID);
            
            // Unique constraint: A pair of users can only have one private chat
            entity.HasIndex(e => new { e.User1Id, e.User2Id }).IsUnique();
            entity.HasIndex(e => new { e.User2Id, e.User1Id }).IsUnique();
            
            // Prevent self-chat
            entity.HasCheckConstraint("CK_PrivateChat_NotSelf", "[User1Id] != [User2Id]");
            
            entity.HasOne(pc => pc.User1)
                  .WithMany(u => u.PrivateChatsAsUser1)
                  .HasForeignKey(pc => pc.User1Id)
                  .OnDelete(DeleteBehavior.Restrict);
            
            entity.HasOne(pc => pc.User2)
                  .WithMany(u => u.PrivateChatsAsUser2)
                  .HasForeignKey(pc => pc.User2Id)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // GroupChatParticipant relationships
        builder.Entity<GroupChatParticipant>(entity =>
        {
            entity.HasKey(e => e.GroupChatParticipantID);
            
            // Unique constraint: A user can only be a participant once per chat
            entity.HasIndex(e => new { e.GroupChatID, e.UserId }).IsUnique();
            
            entity.HasOne(gcp => gcp.GroupChat)
                  .WithMany(gc => gc.Participants)
                  .HasForeignKey(gcp => gcp.GroupChatID)
                  .OnDelete(DeleteBehavior.Cascade);
            
            entity.HasOne(gcp => gcp.User)
                  .WithMany(u => u.GroupChatParticipants)
                  .HasForeignKey(gcp => gcp.UserId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // Filter out soft-deleted chat entities
        builder.Entity<ChatMessage>().HasQueryFilter(cm => !cm.IsDeleted);
        builder.Entity<GroupChat>().HasQueryFilter(gc => !gc.IsDeleted);
        builder.Entity<PrivateChat>().HasQueryFilter(pc => !pc.IsDeleted);
        builder.Entity<GroupChatParticipant>().HasQueryFilter(gcp => !gcp.HasLeft);

        // Notification relationships
        builder.Entity<Notification>(entity =>
        {
            entity.HasKey(e => e.NotificationID);
            
            entity.HasOne(n => n.User)
                  .WithMany(u => u.Notifications)
                  .HasForeignKey(n => n.UserId)
                  .OnDelete(DeleteBehavior.Cascade);
            
            // Index for faster queries
            entity.HasIndex(e => new { e.UserId, e.IsRead, e.IsDeleted });
        });

        // Filter out deleted notifications
        builder.Entity<Notification>().HasQueryFilter(n => !n.IsDeleted);

        // GroupEvent relationships
        builder.Entity<GroupEvent>(entity =>
        {
            entity.HasKey(e => e.GroupEventID);
            
            entity.HasOne(ge => ge.Group)
                  .WithMany(g => g.Events)
                  .HasForeignKey(ge => ge.GroupID)
                  .OnDelete(DeleteBehavior.Cascade);
            
            entity.HasOne(ge => ge.CreatedByUser)
                  .WithMany()
                  .HasForeignKey(ge => ge.CreatedByUserId)
                  .OnDelete(DeleteBehavior.Restrict);
            
            // Configure decimal precision for coordinates
            entity.Property(ge => ge.Latitude)
                  .HasPrecision(18, 8);
            entity.Property(ge => ge.Longitude)
                  .HasPrecision(18, 8);
            
            // Index for faster queries
            entity.HasIndex(e => new { e.GroupID, e.EventDate });
        });

        // GroupEventParticipant relationships
        builder.Entity<GroupEventParticipant>(entity =>
        {
            entity.HasKey(e => e.GroupEventParticipantID);
            
            // Unique constraint: A user can only participate once per event
            entity.HasIndex(e => new { e.GroupEventID, e.UserID }).IsUnique();
            
            entity.HasOne(gep => gep.GroupEvent)
                  .WithMany(ge => ge.Participants)
                  .HasForeignKey(gep => gep.GroupEventID)
                  .OnDelete(DeleteBehavior.Cascade);
            
            entity.HasOne(gep => gep.User)
                  .WithMany()
                  .HasForeignKey(gep => gep.UserID)
                  .OnDelete(DeleteBehavior.Restrict);
        });
    }
}

