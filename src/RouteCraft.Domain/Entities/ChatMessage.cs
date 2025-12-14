namespace RouteCraft.Domain.Entities;

/// <summary>
/// Chat mesajları (hem grup hem özel chat için)
/// </summary>
public class ChatMessage
{
    public int ChatMessageID { get; set; }
    
    /// <summary>
    /// Mesaj içeriği
    /// </summary>
    public string Content { get; set; } = string.Empty;
    
    /// <summary>
    /// Mesajı gönderen kullanıcı ID
    /// </summary>
    public string SenderId { get; set; } = string.Empty;
    
    /// <summary>
    /// Grup chat ID (null ise özel chat)
    /// </summary>
    public int? GroupChatId { get; set; }
    
    /// <summary>
    /// Özel chat ID (null ise grup chat)
    /// </summary>
    public int? PrivateChatId { get; set; }
    
    /// <summary>
    /// Mesaj gönderilme tarihi
    /// </summary>
    public DateTime SentAt { get; set; } = DateTime.UtcNow;
    
    /// <summary>
    /// Mesaj okundu mu?
    /// </summary>
    public bool IsRead { get; set; } = false;
    
    /// <summary>
    /// Mesaj silindi mi? (soft delete)
    /// </summary>
    public bool IsDeleted { get; set; } = false;
    
    // Navigation Properties
    public AppUser Sender { get; set; } = null!;
    public GroupChat? GroupChat { get; set; }
    public PrivateChat? PrivateChat { get; set; }
}

