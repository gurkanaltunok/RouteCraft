namespace RouteCraft.Domain.Entities;

public class TravelPlanRating
{
    public int RatingID { get; set; }
    public int Stars { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    public string UserID { get; set; } = string.Empty;
    public int TravelPlanID { get; set; }
    public bool IsDeleted { get; set; } = false;

    // Navigation Properties
    public AppUser User { get; set; } = null!;
    public TravelPlan TravelPlan { get; set; } = null!;
}

