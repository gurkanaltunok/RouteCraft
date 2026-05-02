using RouteCraft.Application.DTOs.User;

namespace RouteCraft.API.Services;

public interface IUserService
{
    Task<UserProfileResponse?> GetUserProfileAsync(string userId);
    Task<UserProfileResponse?> UpdateUserProfileAsync(string userId, UpdateUserProfileRequest request);
    Task<string?> UploadProfileImageAsync(string userId, IFormFile file);
}




