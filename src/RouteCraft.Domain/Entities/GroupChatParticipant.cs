namespace RouteCraft.Domain.Entities;

/// <summary>
/// Group chat participants
/// </summary>
public class GroupChatParticipant
{
    public int GroupChatParticipantID { get; set; }
    
    /// <summary>
    /// Group chat ID
    /// </summary>
    public int GroupChatID { get; set; }
    
    /// <summary>
    /// User ID
    /// </summary>
    public string UserId { get; set; } = string.Empty;
    
    /// <summary>
    /// Join date
    /// </summary>
    public DateTime JoinedAt { get; set; } = DateTime.UtcNow;
    
    /// <summary>
    /// Last read date
    /// </summary>
    public DateTime? LastReadAt { get; set; }
    
    /// <summary>
    /// Has left?
    /// </summary>
    public bool HasLeft { get; set; } = false;
    
    // Navigation Properties
    public GroupChat GroupChat { get; set; } = null!;
    public AppUser User { get; set; } = null!;
}

