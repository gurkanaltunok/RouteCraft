namespace RouteCraft.Domain.Entities;

/// <summary>
/// Kullanıcı takipleşme ilişkisi
/// </summary>
public class UserFollow
{
    public int UserFollowID { get; set; }
    
    /// <summary>
    /// Takip eden kullanıcı ID
    /// </summary>
    public string FollowerId { get; set; } = string.Empty;
    
    /// <summary>
    /// Takip edilen kullanıcı ID
    /// </summary>
    public string FollowingId { get; set; } = string.Empty;
    
    /// <summary>
    /// Takip etme tarihi
    /// </summary>
    public DateTime FollowedAt { get; set; } = DateTime.UtcNow;
    
    // Navigation Properties
    public AppUser Follower { get; set; } = null!;
    public AppUser Following { get; set; } = null!;
}

