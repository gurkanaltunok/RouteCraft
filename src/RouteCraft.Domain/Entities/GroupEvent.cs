namespace RouteCraft.Domain.Entities;

/// <summary>
/// Group events/activities organized by groups
/// </summary>
public class GroupEvent
{
    public int GroupEventID { get; set; }
    public int GroupID { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime EventDate { get; set; }
    public DateTime? EndDate { get; set; }
    public int TravelPlanID { get; set; } // Route/TravelPlan associated with this event
    public string CreatedByUserId { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public bool IsDeleted { get; set; } = false;

    // Navigation Properties
    public Group Group { get; set; } = null!;
    public TravelPlan TravelPlan { get; set; } = null!;
    public AppUser CreatedByUser { get; set; } = null!;
    public ICollection<GroupEventParticipant> Participants { get; set; } = new List<GroupEventParticipant>();
}

