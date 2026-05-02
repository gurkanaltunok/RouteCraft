namespace RouteCraft.Domain.Enums;

/// <summary>
/// Grup chat türleri
/// </summary>
public enum GroupChatType
{
    /// <summary>
    /// Tartışma kanalı - Tüm üyeler mesaj atabilir
    /// </summary>
    Discussion = 0,
    
    /// <summary>
    /// Duyuru kanalı - Sadece admin mesaj atabilir
    /// </summary>
    Announcement = 1
}
