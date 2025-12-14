using RouteCraft.Domain.Enums;

namespace RouteCraft.Application.DTOs.TravelPlan;

public class CreateTravelPlanRequest
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public RouteType Type { get; set; }
    public DifficultyLevel Difficulty { get; set; }
    public float? TotalDistanceInMeters { get; set; }
    public float? TotalElevationGainInMeters { get; set; }
    public List<CoordinateDto>? RoutePath { get; set; }
}



