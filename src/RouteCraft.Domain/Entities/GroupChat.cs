using RouteCraft.Domain.Enums;

namespace RouteCraft.Domain.Entities;

/// <summary>
/// Grup chat kanalları
/// </summary>
public class GroupChat
{
    public int GroupChatID { get; set; }
    
    /// <summary>
    /// Grup ID (Group entity ile ilişkili)
    /// </summary>
    public int GroupID { get; set; }
    
    /// <summary>
    /// Chat kanalı adı
    /// </summary>
    public string Name { get; set; } = string.Empty;
    
    /// <summary>
    /// Chat kanalı açıklaması
    /// </summary>
    public string? Description { get; set; }
    
    /// <summary>
    /// Chat türü (Announcement veya Discussion)
    /// </summary>
    public GroupChatType ChatType { get; set; } = GroupChatType.Discussion;
    
    /// <summary>
    /// Sadece admin mesaj atabilir mi? (Announcement kanalları için true)
    /// </summary>
    public bool IsAdminOnly { get; set; } = false;
    
    /// <summary>
    /// Oluşturulma tarihi
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    /// <summary>
    /// Silindi mi? (soft delete)
    /// </summary>
    public bool IsDeleted { get; set; } = false;
    
    // Navigation Properties
    public Group Group { get; set; } = null!;
    public ICollection<ChatMessage> Messages { get; set; } = new List<ChatMessage>();
    public ICollection<GroupChatParticipant> Participants { get; set; } = new List<GroupChatParticipant>();
}

