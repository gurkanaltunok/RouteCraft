namespace RouteCraft.Domain.Entities;

/// <summary>
/// Grup chat katılımcıları
/// </summary>
public class GroupChatParticipant
{
    public int GroupChatParticipantID { get; set; }
    
    /// <summary>
    /// Grup chat ID
    /// </summary>
    public int GroupChatID { get; set; }
    
    /// <summary>
    /// Kullanıcı ID
    /// </summary>
    public string UserId { get; set; } = string.Empty;
    
    /// <summary>
    /// Katılım tarihi
    /// </summary>
    public DateTime JoinedAt { get; set; } = DateTime.UtcNow;
    
    /// <summary>
    /// Son okuma tarihi
    /// </summary>
    public DateTime? LastReadAt { get; set; }
    
    /// <summary>
    /// Ayrıldı mı?
    /// </summary>
    public bool HasLeft { get; set; } = false;
    
    // Navigation Properties
    public GroupChat GroupChat { get; set; } = null!;
    public AppUser User { get; set; } = null!;
}

