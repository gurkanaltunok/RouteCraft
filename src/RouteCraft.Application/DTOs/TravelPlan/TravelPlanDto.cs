using RouteCraft.Domain.Enums;

namespace RouteCraft.Application.DTOs.TravelPlan;

public class TravelPlanDto
{
    public int TravelPlanID { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public RouteType Type { get; set; }
    public DifficultyLevel Difficulty { get; set; }
    public float? TotalDistanceInMeters { get; set; }
    public float? TotalElevationGainInMeters { get; set; }
    public decimal AverageRating { get; set; }
    public int TotalRatings { get; set; }
    public string CreatorId { get; set; } = string.Empty;
    public string CreatorName { get; set; } = string.Empty;
    public string? CreatorImageUrl { get; set; }
    public List<CoordinateDto>? RoutePath { get; set; }
    public List<StopDto>? Stops { get; set; }
    public string? CoverImageUrl { get; set; }
    public DateTime CreatedAt { get; set; }
    public bool IsPrivate { get; set; }
}

public class CoordinateDto
{
    public double Longitude { get; set; }
    public double Latitude { get; set; }
}



