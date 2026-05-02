using System.Text.Json.Serialization;

namespace RouteCraft.Application.Common.Interfaces.ExternalServices.Mapbox.Models;

/// <summary>
/// Response from Mapbox Tilequery API for elevation data
/// </summary>
public class MapboxElevationResponse
{
    [JsonPropertyName("type")] 
    public string Type { get; set; } = string.Empty;
    
    [JsonPropertyName("features")] 
    public List<MapboxFeature> Features { get; set; } = new();
}

public class MapboxFeature
{
    [JsonPropertyName("type")] 
    public string Type { get; set; } = string.Empty;
    
    [JsonPropertyName("geometry")] 
    public MapboxGeometry? Geometry { get; set; }
    
    [JsonPropertyName("properties")] 
    public MapboxElevationProperties? Properties { get; set; }
}

public class MapboxGeometry
{
    [JsonPropertyName("type")] 
    public string Type { get; set; } = string.Empty;
    
    [JsonPropertyName("coordinates")] 
    public List<double> Coordinates { get; set; } = new();
}

public class MapboxElevationProperties
{
    [JsonPropertyName("ele")] 
    public double Elevation { get; set; }
    
    [JsonPropertyName("id")] 
    public string Id { get; set; } = string.Empty;
}

