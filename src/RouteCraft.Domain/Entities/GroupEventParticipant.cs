namespace RouteCraft.Domain.Entities;

/// <summary>
/// Participants in group events
/// </summary>
public class GroupEventParticipant
{
    public int GroupEventParticipantID { get; set; }
    public int GroupEventID { get; set; }
    public string UserID { get; set; } = string.Empty;
    public DateTime JoinedAt { get; set; } = DateTime.UtcNow;
    public bool IsDeleted { get; set; } = false;

    // Navigation Properties
    public GroupEvent GroupEvent { get; set; } = null!;
    public AppUser User { get; set; } = null!;
}

