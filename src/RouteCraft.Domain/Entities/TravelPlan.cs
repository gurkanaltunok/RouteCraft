using NetTopologySuite.Geometries;
using RouteCraft.Domain.Enums;

namespace RouteCraft.Domain.Entities;

public class TravelPlan
{
    public int TravelPlanID { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public RouteType Type { get; set; }
    public DifficultyLevel Difficulty { get; set; }
    public float? TotalDistanceInMeters { get; set; }
    public float? TotalElevationGainInMeters { get; set; }
    public LineString? RoutePath { get; set; }
    public decimal AverageRating { get; set; } = 0.00m;
    public int TotalRatings { get; set; } = 0;
    public string CreatorId { get; set; } = string.Empty;
    public bool IsDeleted { get; set; } = false;
    public bool IsPrivate { get; set; } = false; // true: private, false: public
    public string? StopsJson { get; set; }
    public string? CoverImageUrl { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation Properties
    public AppUser Creator { get; set; } = null!;
    public ICollection<DailyPlan> DailyPlans { get; set; } = new List<DailyPlan>();
    public ICollection<TravelPlanRating> Ratings { get; set; } = new List<TravelPlanRating>();
    public ICollection<TravelPlanComment> Comments { get; set; } = new List<TravelPlanComment>();
    public ICollection<UserFavoriteTrip> FavoritedBy { get; set; } = new List<UserFavoriteTrip>();
}

