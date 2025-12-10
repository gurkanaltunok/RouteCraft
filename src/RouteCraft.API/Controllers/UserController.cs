using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using RouteCraft.API.Services;
using RouteCraft.Application.DTOs.User;
using System.IdentityModel.Tokens.Jwt;

namespace RouteCraft.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
public class UserController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly ILogger<UserController> _logger;

    public UserController(IUserService userService, ILogger<UserController> logger)
    {
        _userService = userService;
        _logger = logger;
    }

    [HttpGet("profile")]
    public async Task<ActionResult<UserProfileResponse>> GetProfile()
    {
        try
        {
            _logger.LogInformation("GetProfile endpoint called. User authenticated: {IsAuthenticated}", User.Identity?.IsAuthenticated);
            
            // Log all claims for debugging
            var allClaims = User.Claims.Select(c => $"{c.Type}={c.Value}").ToList();
            _logger.LogInformation("User claims: {Claims}", string.Join(", ", allClaims));
            
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
                         ?? User.FindFirst("sub")?.Value;

            _logger.LogInformation("Extracted userId: {UserId}", userId ?? "NULL");

            if (string.IsNullOrEmpty(userId))
            {
                _logger.LogWarning("User ID not found in token claims.");
                return Unauthorized(new { message = "User ID not found in token." });
            }

            var profile = await _userService.GetUserProfileAsync(userId);
            if (profile == null)
            {
                return NotFound(new { message = "User not found." });
            }

            return Ok(profile);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while getting user profile.");
            return StatusCode(500, new { message = "An error occurred." });
        }
    }

    [HttpPut("profile")]
    public async Task<ActionResult<UserProfileResponse>> UpdateProfile([FromBody] UpdateUserProfileRequest request)
    {
        try
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
                         ?? User.FindFirst(System.Security.Claims.ClaimTypes.Name)?.Value
                         ?? User.FindFirst("sub")?.Value;

            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized(new { message = "User ID not found in token." });
            }

            var profile = await _userService.UpdateUserProfileAsync(userId, request);
            if (profile == null)
            {
                return NotFound(new { message = "User not found." });
            }

            return Ok(profile);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while updating user profile.");
            return StatusCode(500, new { message = "An error occurred." });
        }
    }

    [HttpPost("profile/image")]
    public async Task<ActionResult<UploadImageResponse>> UploadProfileImage(IFormFile file)
    {
        try
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
                         ?? User.FindFirst(System.Security.Claims.ClaimTypes.Name)?.Value
                         ?? User.FindFirst("sub")?.Value;

            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized(new { message = "User ID not found in token." });
            }

            var imageUrl = await _userService.UploadProfileImageAsync(userId, file);
            if (imageUrl == null)
            {
                return NotFound(new { message = "User not found." });
            }

            return Ok(new UploadImageResponse { ImageUrl = imageUrl });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while uploading profile image.");
            return StatusCode(500, new { message = "An error occurred." });
        }
    }
}

