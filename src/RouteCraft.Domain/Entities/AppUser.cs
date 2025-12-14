using Microsoft.AspNetCore.Identity;

namespace RouteCraft.Domain.Entities;

public class AppUser : IdentityUser
{
    // Additional Properties
    public string? ProfileImageUrl { get; set; }
    public string? Bio { get; set; }
    public DateTime? CommentCooldownUntil { get; set; }
    public bool IsActive { get; set; } = true;
    
    // Email Verification
    public string? EmailVerificationCode { get; set; }
    public DateTime? EmailVerificationCodeExpiry { get; set; }

    // Navigation Properties
    public ICollection<TravelPlan> CreatedTravelPlans { get; set; } = new List<TravelPlan>();
    public ICollection<TravelPlanRating> Ratings { get; set; } = new List<TravelPlanRating>();
    public ICollection<TravelPlanComment> TravelPlanComments { get; set; } = new List<TravelPlanComment>();
    public ICollection<UserFavoriteTrip> FavoriteTrips { get; set; } = new List<UserFavoriteTrip>();
    public ICollection<UserGroup> Groups { get; set; } = new List<UserGroup>();
    public ICollection<GroupComment> GroupComments { get; set; } = new List<GroupComment>();
    
    // Follow relationships
    public ICollection<UserFollow> Followers { get; set; } = new List<UserFollow>(); // Beni takip edenler
    public ICollection<UserFollow> Following { get; set; } = new List<UserFollow>(); // Benim takip ettiklerim
    
    // Chat relationships
    public ICollection<ChatMessage> SentMessages { get; set; } = new List<ChatMessage>();
    public ICollection<PrivateChat> PrivateChatsAsUser1 { get; set; } = new List<PrivateChat>();
    public ICollection<PrivateChat> PrivateChatsAsUser2 { get; set; } = new List<PrivateChat>();
    public ICollection<GroupChatParticipant> GroupChatParticipants { get; set; } = new List<GroupChatParticipant>();
    public ICollection<Notification> Notifications { get; set; } = new List<Notification>();
}

