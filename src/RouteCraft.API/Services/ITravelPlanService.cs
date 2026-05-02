using Microsoft.AspNetCore.Http;
using RouteCraft.Application.DTOs.TravelPlan;

namespace RouteCraft.API.Services;

public interface ITravelPlanService
{
    Task<List<TravelPlanDto>> GetAllAsync(string? userId = null);
    Task<List<TravelPlanDto>> GetByTypeAsync(int routeType, string? searchQuery = null, string? userId = null);
    Task<TravelPlanDto?> GetByIdAsync(int id);
    Task<List<TravelPlanDto>> GetMyRoutesAsync(string userId);
    Task<TravelPlanDto> CreateAsync(CreateTravelPlanRequest request, string creatorId);
    Task<TravelPlanDto?> UpdateAsync(int id, CreateTravelPlanRequest request, string userId, bool isAdmin = false);
    Task<bool> DeleteAsync(int id, string userId, bool isAdmin = false);
    Task<string?> UploadCoverImageAsync(int travelPlanId, string userId, IFormFile file);
}


