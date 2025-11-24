using Refit;
using RouteCraft.Application.Common.Interfaces.ExternalServices.Mapbox.Models;

namespace RouteCraft.Infrastructure.Services.Mapbox;

/// <summary>
/// Refit interface for Mapbox API communication
/// This is in the Infrastructure layer as it contains external library-specific attributes
/// </summary>
public interface IMapboxApi
{
    /// <summary>
    /// Gets directions/route information from Mapbox Directions API
    /// </summary>
    /// <param name="profile">The routing profile (e.g., walking, cycling, driving)</param>
    /// <param name="coordinates">Semicolon-separated list of {longitude},{latitude} coordinates</param>
    /// <param name="geometries">Format of the returned geometry (geojson or polyline)</param>
    /// <param name="overview">Type of overview geometry (full, simplified, or false)</param>
    /// <param name="steps">Whether to return turn-by-turn instructions</param>
    /// <param name="accessToken">Mapbox access token</param>
    /// <returns>Mapbox directions response</returns>
    [Get("/directions/v5/mapbox/{profile}/{coordinates}")]
    Task<MapboxDirectionsResponse> GetDirectionsAsync(
        string profile,
        string coordinates,
        [AliasAs("geometries")] string geometries,
        [AliasAs("overview")] string overview,
        [AliasAs("steps")] bool steps,
        [AliasAs("access_token")] string accessToken,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets elevation data for a list of coordinates from Mapbox Tilequery API
    /// </summary>
    /// <param name="longitude">Longitude of the query point</param>
    /// <param name="latitude">Latitude of the query point</param>
    /// <param name="accessToken">Mapbox access token</param>
    /// <returns>Mapbox elevation response</returns>
    [Get("/v4/mapbox.mapbox-terrain-v2/tilequery/{longitude},{latitude}.json")]
    Task<MapboxElevationResponse> GetElevationAsync(
        double longitude,
        double latitude,
        [AliasAs("access_token")] string accessToken,
        CancellationToken cancellationToken = default);
}

