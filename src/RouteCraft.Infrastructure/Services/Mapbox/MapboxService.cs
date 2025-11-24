using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using NetTopologySuite.Geometries;
using RouteCraft.Application.Common.Interfaces.Services;

namespace RouteCraft.Infrastructure.Services.Mapbox;

/// <summary>
/// Implementation of IMapService using Mapbox APIs for route calculations
/// </summary>
public class MapboxService : IMapService
{
    private readonly IMapboxApi _mapboxApi;
    private readonly IConfiguration _configuration;
    private readonly ILogger<MapboxService> _logger;
    private readonly string _accessToken;

    public MapboxService(
        IMapboxApi mapboxApi, 
        IConfiguration configuration,
        ILogger<MapboxService> logger)
    {
        _mapboxApi = mapboxApi;
        _configuration = configuration;
        _logger = logger;
        _accessToken = _configuration["Mapbox:AccessToken"] 
            ?? throw new InvalidOperationException("Mapbox Access Token is not configured");
    }

    /// <summary>
    /// Calculates route metrics including distance and elevation gain
    /// </summary>
    public async Task<RouteCalculationResult> CalculateRouteMetricsAsync(
        List<Coordinate> coordinates, 
        CancellationToken cancellationToken = default)
    {
        try
        {
            if (coordinates == null || coordinates.Count < 2)
            {
                return new RouteCalculationResult
                {
                    IsSuccess = false,
                    ErrorMessage = "At least two coordinates are required to calculate a route"
                };
            }

            _logger.LogInformation("Calculating route metrics for {Count} coordinates", coordinates.Count);

            // Step 1: Get route distance from Mapbox Directions API
            var distance = await CalculateDistanceAsync(coordinates, cancellationToken);
            
            if (distance == null)
            {
                return new RouteCalculationResult
                {
                    IsSuccess = false,
                    ErrorMessage = "Failed to calculate route distance from Mapbox"
                };
            }

            // Step 2: Get elevation data for the route
            var elevationGain = await CalculateElevationGainAsync(coordinates, cancellationToken);
            
            if (elevationGain == null)
            {
                return new RouteCalculationResult
                {
                    IsSuccess = false,
                    ErrorMessage = "Failed to calculate elevation gain from Mapbox"
                };
            }

            // Step 3: Create LineString for database storage
            var lineString = CreateLineString(coordinates);

            _logger.LogInformation(
                "Route calculation completed: Distance={Distance}m, ElevationGain={ElevationGain}m", 
                distance, 
                elevationGain);

            return new RouteCalculationResult
            {
                TotalDistanceInMeters = distance.Value,
                TotalElevationGainInMeters = elevationGain.Value,
                RoutePath = lineString,
                IsSuccess = true
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error calculating route metrics");
            return new RouteCalculationResult
            {
                IsSuccess = false,
                ErrorMessage = $"An error occurred: {ex.Message}"
            };
        }
    }

    /// <summary>
    /// Calculates the total distance using Mapbox Directions API
    /// </summary>
    private async Task<float?> CalculateDistanceAsync(
        List<Coordinate> coordinates, 
        CancellationToken cancellationToken)
    {
        try
        {
            // Format coordinates for Mapbox API: "lon1,lat1;lon2,lat2;..."
            var coordinatesString = string.Join(";", 
                coordinates.Select(c => $"{c.X},{c.Y}"));

            // Call Mapbox Directions API with walking profile (most suitable for hiking)
            var response = await _mapboxApi.GetDirectionsAsync(
                profile: "walking",
                coordinates: coordinatesString,
                geometries: "geojson",
                overview: "full",
                steps: false,
                accessToken: _accessToken,
                cancellationToken: cancellationToken);

            if (response.Code != "Ok" || response.Routes.Count == 0)
            {
                _logger.LogWarning("Mapbox Directions API returned no valid routes");
                return null;
            }

            // Get the total distance from the first (best) route
            var totalDistance = response.Routes[0].Distance;
            
            _logger.LogDebug("Distance calculated: {Distance} meters", totalDistance);
            
            return totalDistance;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error calling Mapbox Directions API");
            return null;
        }
    }

    /// <summary>
    /// Calculates the total elevation gain by querying elevation for each coordinate
    /// </summary>
    private async Task<float?> CalculateElevationGainAsync(
        List<Coordinate> coordinates, 
        CancellationToken cancellationToken)
    {
        try
        {
            var elevations = new List<double>();

            // Query elevation for each coordinate
            // Note: For production, consider batching or sampling for large routes to reduce API calls
            foreach (var coordinate in coordinates)
            {
                var response = await _mapboxApi.GetElevationAsync(
                    longitude: coordinate.X,
                    latitude: coordinate.Y,
                    accessToken: _accessToken,
                    cancellationToken: cancellationToken);

                if (response.Features.Count > 0 && response.Features[0].Properties != null)
                {
                    elevations.Add(response.Features[0].Properties!.Elevation);
                }
                else
                {
                    _logger.LogWarning(
                        "No elevation data for coordinate ({Lon}, {Lat})", 
                        coordinate.X, 
                        coordinate.Y);
                }
            }

            if (elevations.Count < 2)
            {
                _logger.LogWarning("Insufficient elevation data to calculate gain");
                return 0; // Return 0 if we can't calculate elevation gain
            }

            // Calculate total elevation gain (sum of all positive elevation changes)
            float totalGain = 0;
            for (int i = 1; i < elevations.Count; i++)
            {
                var elevationChange = elevations[i] - elevations[i - 1];
                if (elevationChange > 0)
                {
                    totalGain += (float)elevationChange;
                }
            }

            _logger.LogDebug("Elevation gain calculated: {Gain} meters", totalGain);
            
            return totalGain;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error calculating elevation gain");
            return null;
        }
    }

    /// <summary>
    /// Creates a NetTopologySuite LineString from coordinates for database storage
    /// </summary>
    private LineString CreateLineString(List<Coordinate> coordinates)
    {
        var geometryFactory = new GeometryFactory(new PrecisionModel(), 4326); // SRID 4326 = WGS84
        return geometryFactory.CreateLineString(coordinates.ToArray());
    }
}

