namespace RouteCraft.Domain.Entities;

/// <summary>
/// Private chat (between two users)
/// </summary>
public class PrivateChat
{
    public int PrivateChatID { get; set; }
    
    /// <summary>
    /// First user ID
    /// </summary>
    public string User1Id { get; set; } = string.Empty;
    
    /// <summary>
    /// Second user ID
    /// </summary>
    public string User2Id { get; set; } = string.Empty;
    
    /// <summary>
    /// Creation date
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    /// <summary>
    /// User1's last read date
    /// </summary>
    public DateTime? User1LastReadAt { get; set; }
    
    /// <summary>
    /// User2's last read date
    /// </summary>
    public DateTime? User2LastReadAt { get; set; }
    
    /// <summary>
    /// Is deleted? (soft delete)
    /// </summary>
    public bool IsDeleted { get; set; } = false;
    
    // Navigation Properties
    public AppUser User1 { get; set; } = null!;
    public AppUser User2 { get; set; } = null!;
    public ICollection<ChatMessage> Messages { get; set; } = new List<ChatMessage>();
}

