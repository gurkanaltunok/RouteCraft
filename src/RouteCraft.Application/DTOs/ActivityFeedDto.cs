namespace RouteCraft.Application.DTOs;

public class ActivityFeedItemDto
{
    public int ActivityId { get; set; }
    public ActivityType Type { get; set; }
    public DateTime Timestamp { get; set; }
    
    // Actor information (who performed the action)
    public string ActorId { get; set; } = string.Empty;
    public string ActorName { get; set; } = string.Empty;
    public string? ActorImageUrl { get; set; }
    
    // Target information (the affected entity)
    public int? TravelPlanId { get; set; }
    public string? TravelPlanTitle { get; set; }
    public string? TravelPlanCoverImageUrl { get; set; }
    public int? TravelPlanType { get; set; }
    
    // Additional data based on type
    public string? CommentText { get; set; }
    public int? RatingStars { get; set; }
    
    // For follow activities
    public string? TargetUserId { get; set; }
    public string? TargetUserName { get; set; }
    public string? TargetUserImageUrl { get; set; }
}

public enum ActivityType
{
    NewRoute = 1,
    Comment = 2,
    Rating = 3,
    Favorite = 4,
    Follow = 5
}
