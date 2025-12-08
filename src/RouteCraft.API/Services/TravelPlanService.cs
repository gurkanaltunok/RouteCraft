using Microsoft.EntityFrameworkCore;
using NetTopologySuite.Geometries;
using RouteCraft.Application.DTOs.TravelPlan;
using RouteCraft.Domain.Entities;
using RouteCraft.Infrastructure.Persistence;

namespace RouteCraft.API.Services;

public class TravelPlanService : ITravelPlanService
{
    private readonly ApplicationDbContext _context;

    public TravelPlanService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<TravelPlanDto>> GetAllAsync()
    {
        var travelPlans = await _context.TravelPlans
            .Include(tp => tp.Creator)
            .ToListAsync();

        return travelPlans.Select(tp => MapToDto(tp)).ToList();
    }

    public async Task<TravelPlanDto?> GetByIdAsync(int id)
    {
        var travelPlan = await _context.TravelPlans
            .Include(tp => tp.Creator)
            .FirstOrDefaultAsync(tp => tp.TravelPlanID == id);

        return travelPlan == null ? null : MapToDto(travelPlan);
    }

    public async Task<TravelPlanDto> CreateAsync(CreateTravelPlanRequest request, string creatorId)
    {
        LineString? routePath = null;
        if (request.RoutePath != null && request.RoutePath.Count > 0)
        {
            var coordinates = request.RoutePath.Select(c => new Coordinate(c.Longitude, c.Latitude)).ToArray();
            routePath = new LineString(coordinates) { SRID = 4326 };
        }

        var travelPlan = new TravelPlan
        {
            Title = request.Title,
            Description = request.Description,
            Type = request.Type,
            Difficulty = request.Difficulty,
            TotalDistanceInMeters = request.TotalDistanceInMeters,
            TotalElevationGainInMeters = request.TotalElevationGainInMeters,
            RoutePath = routePath,
            CreatorId = creatorId,
            IsDeleted = false
        };

        _context.TravelPlans.Add(travelPlan);
        await _context.SaveChangesAsync();

        var created = await _context.TravelPlans
            .Include(tp => tp.Creator)
            .FirstOrDefaultAsync(tp => tp.TravelPlanID == travelPlan.TravelPlanID);

        return MapToDto(created!);
    }

    public async Task<TravelPlanDto?> UpdateAsync(int id, CreateTravelPlanRequest request, string userId)
    {
        var travelPlan = await _context.TravelPlans
            .FirstOrDefaultAsync(tp => tp.TravelPlanID == id && tp.CreatorId == userId);

        if (travelPlan == null)
        {
            return null;
        }

        LineString? routePath = null;
        if (request.RoutePath != null && request.RoutePath.Count > 0)
        {
            var coordinates = request.RoutePath.Select(c => new Coordinate(c.Longitude, c.Latitude)).ToArray();
            routePath = new LineString(coordinates) { SRID = 4326 };
        }

        travelPlan.Title = request.Title;
        travelPlan.Description = request.Description;
        travelPlan.Type = request.Type;
        travelPlan.Difficulty = request.Difficulty;
        travelPlan.TotalDistanceInMeters = request.TotalDistanceInMeters;
        travelPlan.TotalElevationGainInMeters = request.TotalElevationGainInMeters;
        travelPlan.RoutePath = routePath;

        await _context.SaveChangesAsync();

        var updated = await _context.TravelPlans
            .Include(tp => tp.Creator)
            .FirstOrDefaultAsync(tp => tp.TravelPlanID == id);

        return updated == null ? null : MapToDto(updated);
    }

    public async Task<bool> DeleteAsync(int id, string userId)
    {
        var travelPlan = await _context.TravelPlans
            .FirstOrDefaultAsync(tp => tp.TravelPlanID == id && tp.CreatorId == userId);

        if (travelPlan == null)
        {
            return false;
        }

        travelPlan.IsDeleted = true;
        await _context.SaveChangesAsync();
        return true;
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
            RoutePath = routePath
        };
    }
}


