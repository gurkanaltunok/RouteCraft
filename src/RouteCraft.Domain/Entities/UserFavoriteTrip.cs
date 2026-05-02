namespace RouteCraft.Domain.Entities;

public class UserFavoriteTrip
{
    public string UserID { get; set; } = string.Empty;
    public int TravelPlanID { get; set; }
    public DateTime FavoritedAt { get; set; } = DateTime.UtcNow;

    // Navigation Properties
    public AppUser User { get; set; } = null!;
    public TravelPlan TravelPlan { get; set; } = null!;
}

