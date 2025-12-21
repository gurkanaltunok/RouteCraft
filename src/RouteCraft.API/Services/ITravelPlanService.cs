using Microsoft.AspNetCore.Http;
using RouteCraft.Application.DTOs.TravelPlan;

namespace RouteCraft.API.Services;

public interface ITravelPlanService
{
    Task<List<TravelPlanDto>> GetAllAsync();
    Task<List<TravelPlanDto>> GetByTypeAsync(int routeType, string? searchQuery = null);
    Task<TravelPlanDto?> GetByIdAsync(int id);
    Task<TravelPlanDto> CreateAsync(CreateTravelPlanRequest request, string creatorId);
    Task<TravelPlanDto?> UpdateAsync(int id, CreateTravelPlanRequest request, string userId);
    Task<bool> DeleteAsync(int id, string userId, bool isAdmin = false);
    Task<string?> UploadCoverImageAsync(int travelPlanId, string userId, IFormFile file);
}


