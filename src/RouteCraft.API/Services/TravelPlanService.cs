using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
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

    public TravelPlanService(
        ApplicationDbContext context, 
        IMapService mapService,
        ILogger<TravelPlanService> logger,
        IWebHostEnvironment environment)
    {
        _context = context;
        _mapService = mapService;
        _logger = logger;
        _environment = environment;
    }

    public async Task<List<TravelPlanDto>> GetAllAsync()
    {
        var travelPlans = await _context.TravelPlans
            .Include(tp => tp.Creator)
            .Where(tp => !tp.IsDeleted) // Only get non-deleted travel plans
            .OrderByDescending(tp => tp.TravelPlanID) // Order by newest first
            .ToListAsync();

        return travelPlans.Select(tp => MapToDto(tp)).ToList();
    }

    public async Task<List<TravelPlanDto>> GetByTypeAsync(int routeType, string? searchQuery = null)
    {
        var query = _context.TravelPlans
            .Include(tp => tp.Creator)
            .Where(tp => (int)tp.Type == routeType && !tp.IsDeleted); // Only get non-deleted travel plans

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
            StopsJson = stopsJson,
            CoverImageUrl = request.CoverImageUrl,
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

    public async Task<TravelPlanDto?> UpdateAsync(int id, CreateTravelPlanRequest request, string userId)
    {
        var travelPlan = await _context.TravelPlans
            .FirstOrDefaultAsync(tp => tp.TravelPlanID == id && tp.CreatorId == userId);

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
            RoutePath = routePath,
            Stops = stops,
            CoverImageUrl = tp.CoverImageUrl,
            CreatedAt = tp.CreatedAt
        };
    }
}


