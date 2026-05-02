using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using RouteCraft.Application.DTOs.User;
using RouteCraft.Domain.Entities;

namespace RouteCraft.API.Services;

public class UserService : IUserService
{
    private readonly UserManager<AppUser> _userManager;
    private readonly IWebHostEnvironment _environment;
    private readonly ILogger<UserService> _logger;

    public UserService(
        UserManager<AppUser> userManager,
        IWebHostEnvironment environment,
        ILogger<UserService> logger)
    {
        _userManager = userManager;
        _environment = environment;
        _logger = logger;
    }

    public async Task<UserProfileResponse?> GetUserProfileAsync(string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null)
        {
            return null;
        }

        return new UserProfileResponse
        {
            Id = user.Id,
            UserName = user.UserName ?? string.Empty,
            Email = user.Email ?? string.Empty,
            EmailVerified = user.EmailConfirmed,
            ProfileImageUrl = user.ProfileImageUrl,
            Bio = user.Bio
        };
    }

    public async Task<UserProfileResponse?> UpdateUserProfileAsync(string userId, UpdateUserProfileRequest request)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null)
        {
            return null;
        }

        if (!string.IsNullOrWhiteSpace(request.UserName) && request.UserName != user.UserName)
        {
            var userNameExists = await _userManager.FindByNameAsync(request.UserName);
            if (userNameExists != null && userNameExists.Id != userId)
            {
                throw new InvalidOperationException("Username is already taken.");
            }

            user.UserName = request.UserName;
            user.NormalizedUserName = request.UserName.ToUpperInvariant();
        }

        if (!string.IsNullOrWhiteSpace(request.Email) && request.Email != user.Email)
        {
            var emailExists = await _userManager.FindByEmailAsync(request.Email);
            if (emailExists != null && emailExists.Id != userId)
            {
                throw new InvalidOperationException("Email is already in use.");
            }

            user.Email = request.Email;
            user.NormalizedEmail = request.Email.ToUpperInvariant();
            user.EmailConfirmed = false; // Email değişince doğrulama sıfırlanır
        }

        if (request.Bio != null)
        {
            user.Bio = request.Bio;
        }

        var result = await _userManager.UpdateAsync(user);
        if (!result.Succeeded)
        {
            throw new InvalidOperationException($"Failed to update profile: {string.Join(", ", result.Errors.Select(e => e.Description))}");
        }

        return await GetUserProfileAsync(userId);
    }

    public async Task<string?> UploadProfileImageAsync(string userId, IFormFile file)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null)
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
        var uploadsDir = Path.Combine(wwwrootPath, "uploads", "profiles");
        if (!Directory.Exists(uploadsDir))
        {
            Directory.CreateDirectory(uploadsDir);
        }

        // Generate unique filename
        var fileName = $"{userId}_{Guid.NewGuid()}{fileExtension}";
        var filePath = Path.Combine(uploadsDir, fileName);

        // Delete old profile image if exists
        if (!string.IsNullOrEmpty(user.ProfileImageUrl))
        {
            try
            {
                // ProfileImageUrl format: "/uploads/profiles/filename.jpg"
                var oldFileName = Path.GetFileName(user.ProfileImageUrl);
                if (!string.IsNullOrEmpty(oldFileName))
                {
                    var oldFilePath = Path.Combine(uploadsDir, oldFileName);
                    if (File.Exists(oldFilePath))
                    {
                        File.Delete(oldFilePath);
                        _logger.LogInformation($"Deleted old profile image: {oldFileName}");
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to delete old profile image: {Error}", ex.Message);
            }
        }

        // Save new file
        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        // Update user profile image URL
        var imageUrl = $"/uploads/profiles/{fileName}";
        user.ProfileImageUrl = imageUrl;

        var result = await _userManager.UpdateAsync(user);
        if (!result.Succeeded)
        {
            // Delete uploaded file if user update fails
            try
            {
                File.Delete(filePath);
            }
            catch { }

            throw new InvalidOperationException($"Failed to update profile image: {string.Join(", ", result.Errors.Select(e => e.Description))}");
        }

        return imageUrl;
    }
}

