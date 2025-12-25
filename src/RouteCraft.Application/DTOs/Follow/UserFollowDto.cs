using System.Text.Json.Serialization;

namespace RouteCraft.Application.DTOs.Follow;

public class UserFollowDto
{
    [JsonPropertyName("userFollowID")]
    public int UserFollowID { get; set; }
    
    [JsonPropertyName("followerId")]
    public string FollowerId { get; set; } = string.Empty;
    
    [JsonPropertyName("followerName")]
    public string FollowerName { get; set; } = string.Empty;
    
    [JsonPropertyName("followerImageUrl")]
    public string? FollowerImageUrl { get; set; }
    
    [JsonPropertyName("followingId")]
    public string FollowingId { get; set; } = string.Empty;
    
    [JsonPropertyName("followingName")]
    public string FollowingName { get; set; } = string.Empty;
    
    [JsonPropertyName("followingImageUrl")]
    public string? FollowingImageUrl { get; set; }
    
    [JsonPropertyName("followedAt")]
    public DateTime FollowedAt { get; set; }
}

public class FollowStatusDto
{
    [JsonPropertyName("isFollowing")]
    public bool IsFollowing { get; set; }
    
    [JsonPropertyName("followerCount")]
    public int FollowerCount { get; set; }
    
    [JsonPropertyName("followingCount")]
    public int FollowingCount { get; set; }
}

public class UserProfileSummaryDto
{
    [JsonPropertyName("userId")]
    public string UserId { get; set; } = string.Empty;
    
    [JsonPropertyName("userName")]
    public string UserName { get; set; } = string.Empty;
    
    [JsonPropertyName("email")]
    public string? Email { get; set; }
    
    [JsonPropertyName("profileImageUrl")]
    public string? ProfileImageUrl { get; set; }
    
    [JsonPropertyName("bio")]
    public string? Bio { get; set; }
    
    [JsonPropertyName("followerCount")]
    public int FollowerCount { get; set; }
    
    [JsonPropertyName("followingCount")]
    public int FollowingCount { get; set; }
    
    [JsonPropertyName("travelPlanCount")]
    public int TravelPlanCount { get; set; }
    
    [JsonPropertyName("isFollowing")]
    public bool IsFollowing { get; set; }
    
    [JsonPropertyName("isFollowedBy")]
    public bool IsFollowedBy { get; set; }
    
    [JsonPropertyName("createdAt")]
    public DateTime CreatedAt { get; set; }
}

