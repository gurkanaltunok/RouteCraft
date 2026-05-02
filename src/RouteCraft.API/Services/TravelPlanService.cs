using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using NetTopologySuite.Geometries;
using RouteCraft.Application.Common.Interfaces.Services;
using RouteCraft.Application.DTOs.TravelPlan;
using RouteCraft.Domain.Entities;
using RouteCraft.Infrastructure.Persistence;
using System.Text.Json;

namespace RouteCraft.API.Services;

public class TravelPlanService : ITravelPlanService
{
    private readonly ApplicationDbContext _context;
    private readonly IMapService _mapService;
    private readonly ILogger<TravelPlanService> _logger;
    private readonly IWebHostEnvironment _environment;
    private readonly IConfiguration _configuration;

    public TravelPlanService(
        ApplicationDbContext context, 
        IMapService mapService,
        ILogger<TravelPlanService> logger,
        IWebHostEnvironment environment,
        IConfiguration configuration)
    {
        _context = context;
        _mapService = mapService;
        _logger = logger;
        _environment = environment;
        _configuration = configuration;
    }

    public async Task<List<TravelPlanDto>> GetAllAsync(string? userId = null)
    {
        var query = _context.TravelPlans
            .Include(tp => tp.Creator)
            .Where(tp => !tp.IsDeleted);

        // Filter private routes: show only public routes OR user's own private routes
        if (!string.IsNullOrEmpty(userId))
        {
            query = query.Where(tp => !tp.IsPrivate || tp.CreatorId == userId);
        }
        else
        {
            // If no user is logged in, only show public routes
            query = query.Where(tp => !tp.IsPrivate);
        }

        var travelPlans = await query
            .OrderByDescending(tp => tp.TravelPlanID) // Order by newest first
            .ToListAsync();

        return travelPlans.Select(tp => MapToDto(tp)).ToList();
    }

    public async Task<List<TravelPlanDto>> GetByTypeAsync(int routeType, string? searchQuery = null, string? userId = null)
    {
        var query = _context.TravelPlans
            .Include(tp => tp.Creator)
            .Where(tp => (int)tp.Type == routeType && !tp.IsDeleted);

        // Filter private routes: show only public routes OR user's own private routes
        if (!string.IsNullOrEmpty(userId))
        {
            query = query.Where(tp => !tp.IsPrivate || tp.CreatorId == userId);
        }
        else
        {
            // If no user is logged in, only show public routes
            query = query.Where(tp => !tp.IsPrivate);
        }

        // Apply search filter if provided
        if (!string.IsNullOrWhiteSpace(searchQuery))
        {
            query = query.Where(tp => tp.Title.Contains(searchQuery) || 
                                     (tp.Description != null && tp.Description.Contains(searchQuery)));
        }

        // Order by rating (descending), then by ID for consistent ordering (same ratings will be ordered by creation time)
        var travelPlans = await query
            .OrderByDescending(tp => tp.AverageRating)
            .ThenByDescending(tp => tp.TravelPlanID) // Newer routes first for same ratings
            .ToListAsync();
        
        // Shuffle items with the same rating for randomness
        var groupedByRating = travelPlans.GroupBy(tp => tp.AverageRating).ToList();
        var shuffledPlans = new List<TravelPlan>();
        var random = new Random();
        
        foreach (var group in groupedByRating)
        {
            var items = group.ToList();
            // Shuffle items with same rating using Fisher-Yates algorithm
            for (int i = items.Count - 1; i > 0; i--)
            {
                int j = random.Next(i + 1);
                var temp = items[i];
                items[i] = items[j];
                items[j] = temp;
            }
            shuffledPlans.AddRange(items);
        }
        
        travelPlans = shuffledPlans;

        return travelPlans.Select(tp => MapToDto(tp)).ToList();
    }

    public async Task<TravelPlanDto?> GetByIdAsync(int id)
    {
        var travelPlan = await _context.TravelPlans
            .Include(tp => tp.Creator)
            .FirstOrDefaultAsync(tp => tp.TravelPlanID == id && !tp.IsDeleted); // Only get non-deleted travel plans

        return travelPlan == null ? null : MapToDto(travelPlan);
    }

    public async Task<List<TravelPlanDto>> GetMyRoutesAsync(string userId)
    {
        // Get all routes created by the user (both public and private)
        var travelPlans = await _context.TravelPlans
            .Include(tp => tp.Creator)
            .Where(tp => tp.CreatorId == userId && !tp.IsDeleted)
            .OrderByDescending(tp => tp.TravelPlanID) // Order by newest first
            .ToListAsync();

        return travelPlans.Select(tp => MapToDto(tp)).ToList();
    }

    public async Task<TravelPlanDto> CreateAsync(CreateTravelPlanRequest request, string creatorId)
    {
        float? totalDistance = request.TotalDistanceInMeters;
        float? totalElevationGain = request.TotalElevationGainInMeters;
        LineString? routePath = null;

        // If RoutePath is provided, calculate metrics using Mapbox API
        if (request.RoutePath != null && request.RoutePath.Count >= 2)
        {
            try
            {
                // Convert CoordinateDto to NetTopologySuite Coordinate
                var coordinates = request.RoutePath
                    .Select(c => new Coordinate(c.Longitude, c.Latitude))
                    .ToList();

                // Calculate route metrics using Mapbox API
                var routeCalculation = await _mapService.CalculateRouteMetricsAsync(coordinates);

                if (routeCalculation.IsSuccess)
                {
                    // Use calculated values from Mapbox (more accurate)
                    totalDistance = routeCalculation.TotalDistanceInMeters;
                    totalElevationGain = routeCalculation.TotalElevationGainInMeters;
                    routePath = routeCalculation.RoutePath;

                    _logger.LogInformation(
                        "Route metrics calculated successfully: Distance={Distance}m, ElevationGain={ElevationGain}m",
                        totalDistance, totalElevationGain);
                }
                else
                {
                    // If Mapbox calculation failed, use frontend values or create LineString from coordinates
                    _logger.LogWarning(
                        "Mapbox route calculation failed: {Error}. Using frontend-provided values or fallback.",
                        routeCalculation.ErrorMessage);

                    // Create LineString from coordinates as fallback
                    routePath = new LineString(coordinates.ToArray()) { SRID = 4326 };
                }
            }
            catch (Exception ex)
            {
                // If Mapbox service throws an exception, log and use fallback
                _logger.LogError(ex, "Error calling Mapbox service for route calculation. Using fallback values.");

                // Create LineString from coordinates as fallback
                if (request.RoutePath != null && request.RoutePath.Count > 0)
                {
                    var coordinates = request.RoutePath
                        .Select(c => new Coordinate(c.Longitude, c.Latitude))
                        .ToArray();
                    routePath = new LineString(coordinates) { SRID = 4326 };
                }
            }
        }
        else if (request.RoutePath != null && request.RoutePath.Count > 0)
        {
            // If RoutePath has only one coordinate, just create LineString without calculation
            var coordinates = request.RoutePath
                .Select(c => new Coordinate(c.Longitude, c.Latitude))
                .ToArray();
            routePath = new LineString(coordinates) { SRID = 4326 };
        }

        // Serialize stops to JSON
        string? stopsJson = null;
        if (request.Stops != null && request.Stops.Count > 0)
        {
            stopsJson = JsonSerializer.Serialize(request.Stops);
        }

        // Validate creator exists (AppUser is in Users table via Identity)
        var creatorExists = await _context.Set<AppUser>().AnyAsync(u => u.Id == creatorId);
        if (!creatorExists)
        {
            _logger.LogError("Creator with ID {CreatorId} does not exist in database", creatorId);
            throw new InvalidOperationException($"Creator with ID '{creatorId}' does not exist.");
        }

        // Cover image URL - only set if provided, otherwise leave as null
        // Note: Frontend sends cover image separately via upload endpoint, so request.CoverImageUrl is usually null/empty
        string? coverImageUrl = string.IsNullOrWhiteSpace(request.CoverImageUrl) ? null : request.CoverImageUrl;
        
        if (coverImageUrl != null)
        {
            _logger.LogInformation("Using provided cover image URL from request: {CoverImageUrl}", coverImageUrl);
        }
        else
        {
            _logger.LogInformation("No cover image provided in request. CoverImageUrl will be set to null.");
        }

        var travelPlan = new TravelPlan
        {
            Title = request.Title,
            Description = request.Description,
            Type = request.Type,
            Difficulty = request.Difficulty,
            TotalDistanceInMeters = totalDistance,
            TotalElevationGainInMeters = totalElevationGain,
            RoutePath = routePath,
            CreatorId = creatorId,
            IsDeleted = false,
            IsPrivate = request.IsPrivate,
            StopsJson = stopsJson,
            CoverImageUrl = coverImageUrl,
            CreatedAt = DateTime.UtcNow
        };

        try
        {
            _context.TravelPlans.Add(travelPlan);
            await _context.SaveChangesAsync();
            _logger.LogInformation("Travel plan saved successfully with ID: {TravelPlanId}", travelPlan.TravelPlanID);
        }
        catch (DbUpdateException dbEx)
        {
            _logger.LogError(dbEx, "Database error while saving travel plan. Inner exception: {InnerException}", dbEx.InnerException?.Message);
            
            // Check for specific database errors
            if (dbEx.InnerException != null)
            {
                var innerMessage = dbEx.InnerException.Message;
                if (innerMessage.Contains("FOREIGN KEY"))
                {
                    throw new InvalidOperationException("Creator ID is invalid or does not exist in the database.");
                }
                if (innerMessage.Contains("Cannot insert"))
                {
                    throw new InvalidOperationException($"Database constraint violation: {innerMessage}");
                }
            }
            
            throw new InvalidOperationException($"Failed to save travel plan to database: {dbEx.Message}", dbEx);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error while saving travel plan: {Message}", ex.Message);
            throw;
        }

        var created = await _context.TravelPlans
            .Include(tp => tp.Creator)
            .FirstOrDefaultAsync(tp => tp.TravelPlanID == travelPlan.TravelPlanID);

        if (created == null)
        {
            _logger.LogError("Travel plan was saved but could not be retrieved. ID: {TravelPlanId}", travelPlan.TravelPlanID);
            throw new InvalidOperationException("Travel plan was saved but could not be retrieved.");
        }

        return MapToDto(created);
    }

    public async Task<TravelPlanDto?> UpdateAsync(int id, CreateTravelPlanRequest request, string userId, bool isAdmin = false)
    {
        var travelPlan = await _context.TravelPlans
            .FirstOrDefaultAsync(tp => tp.TravelPlanID == id && (isAdmin || tp.CreatorId == userId));

        if (travelPlan == null)
        {
            return null;
        }

        float? totalDistance = request.TotalDistanceInMeters;
        float? totalElevationGain = request.TotalElevationGainInMeters;
        LineString? routePath = null;

        // If RoutePath is provided, calculate metrics using Mapbox API
        if (request.RoutePath != null && request.RoutePath.Count >= 2)
        {
            try
            {
                // Convert CoordinateDto to NetTopologySuite Coordinate
                var coordinates = request.RoutePath
                    .Select(c => new Coordinate(c.Longitude, c.Latitude))
                    .ToList();

                // Calculate route metrics using Mapbox API
                var routeCalculation = await _mapService.CalculateRouteMetricsAsync(coordinates);

                if (routeCalculation.IsSuccess)
                {
                    // Use calculated values from Mapbox (more accurate)
                    totalDistance = routeCalculation.TotalDistanceInMeters;
                    totalElevationGain = routeCalculation.TotalElevationGainInMeters;
                    routePath = routeCalculation.RoutePath;

                    _logger.LogInformation(
                        "Route metrics calculated successfully for update: Distance={Distance}m, ElevationGain={ElevationGain}m",
                        totalDistance, totalElevationGain);
                }
                else
                {
                    // If Mapbox calculation failed, use frontend values or create LineString from coordinates
                    _logger.LogWarning(
                        "Mapbox route calculation failed during update: {Error}. Using frontend-provided values or fallback.",
                        routeCalculation.ErrorMessage);

                    // Create LineString from coordinates as fallback
                    routePath = new LineString(coordinates.ToArray()) { SRID = 4326 };
                }
            }
            catch (Exception ex)
            {
                // If Mapbox service throws an exception, log and use fallback
                _logger.LogError(ex, "Error calling Mapbox service for route calculation during update. Using fallback values.");

                // Create LineString from coordinates as fallback
                if (request.RoutePath != null && request.RoutePath.Count > 0)
                {
                    var coordinates = request.RoutePath
                        .Select(c => new Coordinate(c.Longitude, c.Latitude))
                        .ToArray();
                    routePath = new LineString(coordinates) { SRID = 4326 };
                }
            }
        }
        else if (request.RoutePath != null && request.RoutePath.Count > 0)
        {
            // If RoutePath has only one coordinate, just create LineString without calculation
            var coordinates = request.RoutePath
                .Select(c => new Coordinate(c.Longitude, c.Latitude))
                .ToArray();
            routePath = new LineString(coordinates) { SRID = 4326 };
        }

        // Serialize stops to JSON
        string? stopsJson = null;
        if (request.Stops != null && request.Stops.Count > 0)
        {
            stopsJson = JsonSerializer.Serialize(request.Stops);
        }

        travelPlan.Title = request.Title;
        travelPlan.Description = request.Description;
        travelPlan.Type = request.Type;
        travelPlan.Difficulty = request.Difficulty;
        travelPlan.TotalDistanceInMeters = totalDistance;
        travelPlan.TotalElevationGainInMeters = totalElevationGain;
        travelPlan.RoutePath = routePath;
        travelPlan.StopsJson = stopsJson;
        if (!string.IsNullOrEmpty(request.CoverImageUrl))
        {
            travelPlan.CoverImageUrl = request.CoverImageUrl;
        }

        await _context.SaveChangesAsync();

        var updated = await _context.TravelPlans
            .Include(tp => tp.Creator)
            .FirstOrDefaultAsync(tp => tp.TravelPlanID == id);

        return updated == null ? null : MapToDto(updated);
    }

    public async Task<bool> DeleteAsync(int id, string userId, bool isAdmin = false)
    {
        var travelPlan = await _context.TravelPlans
            .FirstOrDefaultAsync(tp => tp.TravelPlanID == id && (isAdmin || tp.CreatorId == userId));

        if (travelPlan == null)
        {
            return false;
        }

        travelPlan.IsDeleted = true;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<string?> UploadCoverImageAsync(int travelPlanId, string userId, IFormFile file)
    {
        var travelPlan = await _context.TravelPlans
            .FirstOrDefaultAsync(tp => tp.TravelPlanID == travelPlanId && tp.CreatorId == userId);

        if (travelPlan == null)
        {
            return null;
        }

        // Validate file
        if (file == null || file.Length == 0)
        {
            throw new ArgumentException("No file provided.");
        }

        // Check file size (max 5MB)
        if (file.Length > 5 * 1024 * 1024)
        {
            throw new ArgumentException("File size exceeds 5MB limit.");
        }

        // Check file type
        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
        var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!allowedExtensions.Contains(fileExtension))
        {
            throw new ArgumentException("Invalid file type. Allowed types: JPG, JPEG, PNG, GIF, WEBP");
        }

        // Create uploads directory if it doesn't exist
        var wwwrootPath = Path.Combine(_environment.ContentRootPath, "wwwroot");
        if (!Directory.Exists(wwwrootPath))
        {
            Directory.CreateDirectory(wwwrootPath);
        }
        var uploadsDir = Path.Combine(wwwrootPath, "uploads", "routes");
        if (!Directory.Exists(uploadsDir))
        {
            Directory.CreateDirectory(uploadsDir);
        }

        // Generate unique filename
        var fileName = $"{travelPlanId}_{Guid.NewGuid()}{fileExtension}";
        var filePath = Path.Combine(uploadsDir, fileName);

        // Delete old cover image if exists
        if (!string.IsNullOrEmpty(travelPlan.CoverImageUrl))
        {
            try
            {
                var oldFileName = Path.GetFileName(travelPlan.CoverImageUrl);
                if (!string.IsNullOrEmpty(oldFileName))
                {
                    var oldFilePath = Path.Combine(uploadsDir, oldFileName);
                    if (File.Exists(oldFilePath))
                    {
                        File.Delete(oldFilePath);
                        _logger.LogInformation($"Deleted old cover image: {oldFileName}");
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to delete old cover image: {Error}", ex.Message);
            }
        }

        // Save new file
        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        // Update travel plan cover image URL
        var imageUrl = $"/uploads/routes/{fileName}";
        travelPlan.CoverImageUrl = imageUrl;

        await _context.SaveChangesAsync();

        return imageUrl;
    }

    private TravelPlanDto MapToDto(TravelPlan tp)
    {
        List<CoordinateDto>? routePath = null;
        if (tp.RoutePath != null)
        {
            routePath = tp.RoutePath.Coordinates.Select(c => new CoordinateDto
            {
                Longitude = c.X,
                Latitude = c.Y
            }).ToList();
        }

        // Deserialize stops from JSON
        List<StopDto>? stops = null;
        if (!string.IsNullOrEmpty(tp.StopsJson))
        {
            try
            {
                stops = JsonSerializer.Deserialize<List<StopDto>>(tp.StopsJson);
            }
            catch (JsonException ex)
            {
                _logger.LogWarning(ex, "Failed to deserialize stops JSON for travel plan {TravelPlanId}", tp.TravelPlanID);
            }
        }

        return new TravelPlanDto
        {
            TravelPlanID = tp.TravelPlanID,
            Title = tp.Title,
            Description = tp.Description,
            Type = tp.Type,
            Difficulty = tp.Difficulty,
            TotalDistanceInMeters = tp.TotalDistanceInMeters,
            TotalElevationGainInMeters = tp.TotalElevationGainInMeters,
            AverageRating = tp.AverageRating,
            TotalRatings = tp.TotalRatings,
            CreatorId = tp.CreatorId,
            CreatorName = tp.Creator?.UserName ?? string.Empty,
            CreatorImageUrl = tp.Creator?.ProfileImageUrl,
            RoutePath = routePath,
            Stops = stops,
            CoverImageUrl = tp.CoverImageUrl,
            CreatedAt = tp.CreatedAt,
            IsPrivate = tp.IsPrivate
        };
    }

    /// <summary>
    /// Generates a default cover image URL using Mapbox Static Image API
    /// Creates a bird's eye view of the route with the route path overlay
    /// </summary>
    private async Task<string?> GenerateDefaultCoverImageAsync(LineString? routePath, List<CoordinateDto>? routePathDto)
    {
        try
        {
            var mapboxToken = _configuration["Mapbox:AccessToken"];
            if (string.IsNullOrEmpty(mapboxToken))
            {
                _logger.LogWarning("Mapbox AccessToken not found in configuration. Using default placeholder.");
                return "https://via.placeholder.com/1280x720?text=Plan+Your+Trip";
            }

            double centerLon = 0;
            double centerLat = 0;
            int zoom = 11;
            bool hasValidCoordinates = false;
            List<(double lon, double lat)> allCoordinates = new();

            // Try to get coordinates from LineString (routePath)
            if (routePath != null && routePath.Coordinates.Count() > 0)
            {
                var coordinates = routePath.Coordinates.ToList();
                allCoordinates = coordinates.Select(c => (c.X, c.Y)).ToList();
                var lons = coordinates.Select(c => c.X).ToList();
                var lats = coordinates.Select(c => c.Y).ToList();

                if (lons.Count > 0 && lats.Count > 0)
                {
                    var minLon = lons.Min();
                    var maxLon = lons.Max();
                    var minLat = lats.Min();
                    var maxLat = lats.Max();

                    centerLon = (minLon + maxLon) / 2.0;
                    centerLat = (minLat + maxLat) / 2.0;

                    // Calculate zoom level based on bounding box size
                    var lonDiff = maxLon - minLon;
                    var latDiff = maxLat - minLat;
                    var maxDiff = Math.Max(lonDiff, latDiff);

                    // Adjust zoom based on area covered
                    if (maxDiff > 1.0) zoom = 8;      // Very large area (country level)
                    else if (maxDiff > 0.5) zoom = 9;  // Large area (state level)
                    else if (maxDiff > 0.1) zoom = 10; // Medium area (city level)
                    else if (maxDiff > 0.05) zoom = 11; // Small area (district level)
                    else if (maxDiff > 0.01) zoom = 12; // Very small area (neighborhood)
                    else zoom = 13;                     // Tiny area (street level)

                    hasValidCoordinates = true;
                }
            }
            // Fallback to RoutePathDto if LineString is not available
            else if (routePathDto != null && routePathDto.Count > 0)
            {
                allCoordinates = routePathDto.Select(c => (c.Longitude, c.Latitude)).ToList();
                var lons = routePathDto.Select(c => c.Longitude).ToList();
                var lats = routePathDto.Select(c => c.Latitude).ToList();

                if (lons.Count > 0 && lats.Count > 0)
                {
                    var minLon = lons.Min();
                    var maxLon = lons.Max();
                    var minLat = lats.Min();
                    var maxLat = lats.Max();

                    centerLon = (minLon + maxLon) / 2.0;
                    centerLat = (minLat + maxLat) / 2.0;

                    // Calculate zoom level
                    var lonDiff = maxLon - minLon;
                    var latDiff = maxLat - minLat;
                    var maxDiff = Math.Max(lonDiff, latDiff);

                    if (maxDiff > 1.0) zoom = 8;
                    else if (maxDiff > 0.5) zoom = 9;
                    else if (maxDiff > 0.1) zoom = 10;
                    else if (maxDiff > 0.05) zoom = 11;
                    else if (maxDiff > 0.01) zoom = 12;
                    else zoom = 13;

                    hasValidCoordinates = true;
                }
            }

            if (!hasValidCoordinates || allCoordinates.Count == 0)
            {
                _logger.LogInformation("No valid coordinates found for cover image generation. Using default placeholder.");
                return "https://via.placeholder.com/1280x720?text=Plan+Your+Trip";
            }

            // Generate Mapbox Static Image URL with route path overlay
            // Format: https://api.mapbox.com/styles/v1/{style}/static/{overlay}/{lon},{lat},{zoom}/{width}x{height}?access_token={token}
            var style = "mapbox/outdoors-v12";
            var width = 1280;
            var height = 720;

            // Build path overlay for route line
            // Path format: path-{strokeWidth}+{strokeColor}({lon1},{lat1};{lon2},{lat2};...)
            // Limit coordinates to avoid URL length issues (max ~2000 chars for URL)
            var pathCoordinates = allCoordinates;
            if (pathCoordinates.Count > 100)
            {
                // Sample coordinates if too many (keep first, last, and evenly spaced middle points)
                var sampled = new List<(double lon, double lat)>();
                sampled.Add(pathCoordinates[0]); // First point
                
                var step = pathCoordinates.Count / 50; // Sample ~50 points
                for (int i = step; i < pathCoordinates.Count - step; i += step)
                {
                    sampled.Add(pathCoordinates[i]);
                }
                
                sampled.Add(pathCoordinates[pathCoordinates.Count - 1]); // Last point
                pathCoordinates = sampled;
            }

            var pathString = string.Join(";", pathCoordinates.Select(c => $"{c.lon},{c.lat}"));
            // Route color: #1C4633 (dark green) with 4px width, remove # from color
            // Mapbox path format: path-{width}+{color}({coordinates})
            var pathOverlay = $"path-4+1C4633({pathString})";

            // Add start and end markers
            var startCoord = allCoordinates[0];
            var endCoord = allCoordinates[allCoordinates.Count - 1];
            // Mapbox pin format: pin-s-{label}+{color}({lon},{lat})
            var startMarker = $"pin-s-start+10B981({startCoord.lon},{startCoord.lat})"; // Green start marker
            var endMarker = $"pin-s-end+EF4444({endCoord.lon},{endCoord.lat})"; // Red end marker

            // Combine overlays: path, start marker, end marker
            // Mapbox format: overlay1,overlay2,overlay3/{lon},{lat},{zoom}
            // Note: Only parentheses need URL encoding in Mapbox Static API
            var overlays = $"{pathOverlay},{startMarker},{endMarker}";
            // Encode only parentheses, keep commas and semicolons as they are separators
            var encodedOverlays = overlays.Replace("(", "%28").Replace(")", "%29");

            // Build the URL - overlays go before the center coordinates
            // Format: https://api.mapbox.com/styles/v1/{style}/static/{overlays}/{lon},{lat},{zoom}/{width}x{height}?access_token={token}
            var imageUrl = $"https://api.mapbox.com/styles/v1/{style}/static/{encodedOverlays}/{centerLon},{centerLat},{zoom}/{width}x{height}?access_token={mapboxToken}";

            _logger.LogInformation("Generated default cover image URL with route path overlay: Center=({Lon},{Lat}), Zoom={Zoom}, Points={Points}, URL={Url}", 
                centerLon, centerLat, zoom, pathCoordinates.Count, imageUrl);

            return imageUrl;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating default cover image URL. Using fallback placeholder.");
            return "https://via.placeholder.com/1280x720?text=Plan+Your+Trip";
        }
    }
}


