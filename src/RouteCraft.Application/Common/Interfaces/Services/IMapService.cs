using NetTopologySuite.Geometries;

namespace RouteCraft.Application.Common.Interfaces.Services;

/// <summary>
/// Service interface for map-related operations including route calculations
/// </summary>
public interface IMapService
{
    /// <summary>
    /// Calculates the total distance and elevation gain for a hiking route
    /// </summary>
    /// <param name="coordinates">List of coordinates (longitude, latitude) representing the route path</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Route calculation result containing distance, elevation gain, and the route path</returns>
    Task<RouteCalculationResult> CalculateRouteMetricsAsync(
        List<Coordinate> coordinates, 
        CancellationToken cancellationToken = default);
}

/// <summary>
/// Result of route calculation containing all relevant metrics
/// </summary>
public class RouteCalculationResult
{
    /// <summary>
    /// Total distance in meters
    /// </summary>
    public float TotalDistanceInMeters { get; set; }
    
    /// <summary>
    /// Total elevation gain in meters
    /// </summary>
    public float TotalElevationGainInMeters { get; set; }
    
    /// <summary>
    /// The calculated route path as LineString (for storage in database)
    /// </summary>
    public LineString RoutePath { get; set; } = null!;
    
    /// <summary>
    /// Indicates if the calculation was successful
    /// </summary>
    public bool IsSuccess { get; set; }
    
    /// <summary>
    /// Error message if calculation failed
    /// </summary>
    public string? ErrorMessage { get; set; }
}

