namespace RouteCraft.Domain.Entities;

/// <summary>
/// Özel chat (iki kullanıcı arasında)
/// </summary>
public class PrivateChat
{
    public int PrivateChatID { get; set; }
    
    /// <summary>
    /// İlk kullanıcı ID
    /// </summary>
    public string User1Id { get; set; } = string.Empty;
    
    /// <summary>
    /// İkinci kullanıcı ID
    /// </summary>
    public string User2Id { get; set; } = string.Empty;
    
    /// <summary>
    /// Oluşturulma tarihi
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    /// <summary>
    /// User1'in son okuma tarihi
    /// </summary>
    public DateTime? User1LastReadAt { get; set; }
    
    /// <summary>
    /// User2'in son okuma tarihi
    /// </summary>
    public DateTime? User2LastReadAt { get; set; }
    
    /// <summary>
    /// Silindi mi? (soft delete)
    /// </summary>
    public bool IsDeleted { get; set; } = false;
    
    // Navigation Properties
    public AppUser User1 { get; set; } = null!;
    public AppUser User2 { get; set; } = null!;
    public ICollection<ChatMessage> Messages { get; set; } = new List<ChatMessage>();
}

