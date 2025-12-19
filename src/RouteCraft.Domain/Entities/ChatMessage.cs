namespace RouteCraft.Domain.Entities;

/// <summary>
/// Chat messages (for both group and private chat)
/// </summary>
public class ChatMessage
{
    public int ChatMessageID { get; set; }
    
    /// <summary>
    /// Message content
    /// </summary>
    public string Content { get; set; } = string.Empty;
    
    /// <summary>
    /// Sender user ID
    /// </summary>
    public string SenderId { get; set; } = string.Empty;
    
    /// <summary>
    /// Group chat ID (null if private chat)
    /// </summary>
    public int? GroupChatId { get; set; }
    
    /// <summary>
    /// Private chat ID (null if group chat)
    /// </summary>
    public int? PrivateChatId { get; set; }
    
    /// <summary>
    /// Message sent date
    /// </summary>
    public DateTime SentAt { get; set; } = DateTime.UtcNow;
    
    /// <summary>
    /// Is message read?
    /// </summary>
    public bool IsRead { get; set; } = false;
    
    /// <summary>
    /// Is message deleted? (soft delete)
    /// </summary>
    public bool IsDeleted { get; set; } = false;
    
    // Navigation Properties
    public AppUser Sender { get; set; } = null!;
    public GroupChat? GroupChat { get; set; }
    public PrivateChat? PrivateChat { get; set; }
}

