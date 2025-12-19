namespace RouteCraft.Domain.Entities;

/// <summary>
/// User follow relationship
/// </summary>
public class UserFollow
{
    public int UserFollowID { get; set; }
    
    /// <summary>
    /// Follower user ID
    /// </summary>
    public string FollowerId { get; set; } = string.Empty;
    
    /// <summary>
    /// Following user ID
    /// </summary>
    public string FollowingId { get; set; } = string.Empty;
    
    /// <summary>
    /// Follow date
    /// </summary>
    public DateTime FollowedAt { get; set; } = DateTime.UtcNow;
    
    // Navigation Properties
    public AppUser Follower { get; set; } = null!;
    public AppUser Following { get; set; } = null!;
}

