using System.Text.Json.Serialization;

namespace RouteCraft.Application.Common.Interfaces.ExternalServices.Mapbox.Models;

public class MapboxDirectionsResponse
{
    [JsonPropertyName("code")] public string Code { get; set; } = string.Empty;
    [JsonPropertyName("routes")] public List<MapboxRoute> Routes { get; set; } = new();
    [JsonPropertyName("waypoints")] public List<MapboxWaypoint> Waypoints { get; set; } = new();
}

public class MapboxRoute
{
    [JsonPropertyName("distance")] public float Distance { get; set; }
    [JsonPropertyName("duration")] public float Duration { get; set; }
    [JsonPropertyName("geometry")] public object? Geometry { get; set; }
    [JsonPropertyName("legs")] public List<MapboxLeg> Legs { get; set; } = new();
}

public class MapboxLeg
{
    [JsonPropertyName("distance")] public float Distance { get; set; }
    [JsonPropertyName("duration")] public float Duration { get; set; }
    [JsonPropertyName("steps")] public List<MapboxStep> Steps { get; set; } = new();
}

public class MapboxStep
{
    [JsonPropertyName("distance")] public float Distance { get; set; }
    [JsonPropertyName("duration")] public float Duration { get; set; }
    [JsonPropertyName("geometry")] public object? Geometry { get; set; }
}

public class MapboxWaypoint
{
    [JsonPropertyName("name")] public string Name { get; set; } = string.Empty;
    [JsonPropertyName("location")] public List<double> Location { get; set; } = new();
}
