using RouteCraft.Domain.Enums;

namespace RouteCraft.Domain.Entities;

public class TravelPlanComment
{
    public int CommentID { get; set; }
    public string Text { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    public CommentStatus Status { get; set; } = CommentStatus.Pending;
    public float? ToxicityScore { get; set; }
    public string AuthorID { get; set; } = string.Empty;
    public int TravelPlanID { get; set; }
    public bool IsDeleted { get; set; } = false;

    // Navigation Properties
    public AppUser Author { get; set; } = null!;
    public TravelPlan TravelPlan { get; set; } = null!;
}

