namespace RouteCraft.Application.Common.Interfaces.ExternalServices.Mapbox.Models;

/// <summary>
/// Request parameters for Mapbox Directions API
/// </summary>
public class MapboxDirectionsRequest
{
    /// <summary>
    /// Routing profile (walking, cycling-regular, driving, etc.)
    /// </summary>
    public string Profile { get; set; } = "walking";
    
    /// <summary>
    /// List of coordinates in format: longitude,latitude
    /// </summary>
    public List<MapboxCoordinate> Coordinates { get; set; } = new();
    
    /// <summary>
    /// Format of returned geometry (geojson, polyline, polyline6)
    /// </summary>
    public string Geometries { get; set; } = "geojson";
    
    /// <summary>
    /// Type of overview geometry (full, simplified, false)
    /// </summary>
    public string Overview { get; set; } = "full";
    
    /// <summary>
    /// Whether to include turn-by-turn instructions
    /// </summary>
    public bool Steps { get; set; } = true;
}

/// <summary>
/// Represents a coordinate for Mapbox API
/// </summary>
public class MapboxCoordinate
{
    public double Longitude { get; set; }
    public double Latitude { get; set; }

    public override string ToString() => $"{Longitude},{Latitude}";
}

