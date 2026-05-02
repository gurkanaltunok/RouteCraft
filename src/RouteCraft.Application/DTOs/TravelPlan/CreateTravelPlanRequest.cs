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
    public List<StopDto>? Stops { get; set; }
    public string? CoverImageUrl { get; set; }
    public bool IsPrivate { get; set; } = false;
}

public class StopDto
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public string? Category { get; set; }
    public string? PlaceId { get; set; }
}



