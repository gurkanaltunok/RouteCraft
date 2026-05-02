using MediatR;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using RouteCraft.Application.DTOs;
using RouteCraft.Application.DTOs.TravelPlan;
using RouteCraft.Application.Features.Feed.Queries;
using RouteCraft.Application.Features.TravelPlan.Queries;
using RouteCraft.API.Services;
using RouteCraft.Domain.Entities;
using System.Security.Claims;

namespace RouteCraft.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TravelPlansController : ControllerBase
{
    private readonly ITravelPlanService _travelPlanService;
    private readonly IMediator _mediator;
    private readonly ILogger<TravelPlansController> _logger;
    private readonly UserManager<AppUser> _userManager;
    private readonly IWebHostEnvironment _environment;

    public TravelPlansController(ITravelPlanService travelPlanService, IMediator mediator, ILogger<TravelPlansController> logger, UserManager<AppUser> userManager, IWebHostEnvironment environment)
    {
        _travelPlanService = travelPlanService;
        _mediator = mediator;
        _logger = logger;
        _userManager = userManager;
        _environment = environment;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<List<TravelPlanDto>>> GetAll([FromQuery] int? type = null, [FromQuery] string? search = null)
    {
        try
        {
            // Get current user ID if authenticated (for filtering private routes)
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
            
            _logger.LogInformation("GetAll TravelPlans - UserId: {UserId}, IsAuthenticated: {IsAuth}, Type: {Type}", 
                userId ?? "NULL", User.Identity?.IsAuthenticated ?? false, type);
            
            List<TravelPlanDto> travelPlans;
            
            if (type.HasValue)
            {
                // Filter by route type with optional search
                travelPlans = await _travelPlanService.GetByTypeAsync(type.Value, search, userId);
            }
            else
            {
                // Get all travel plans
                travelPlans = await _travelPlanService.GetAllAsync(userId);
            }
            
            return Ok(travelPlans);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while retrieving travel plan list.");
            return StatusCode(500, new { message = "An error occurred." });
        }
    }

    [HttpGet("{id}")]
    [AllowAnonymous]
    public async Task<ActionResult<TravelPlanDto>> GetById(int id)
    {
        try
        {
            var travelPlan = await _travelPlanService.GetByIdAsync(id);
            if (travelPlan == null)
            {
                return NotFound(new { message = "Travel plan not found." });
            }

            return Ok(travelPlan);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while retrieving travel plan.");
            return StatusCode(500, new { message = "An error occurred." });
        }
    }

    [HttpGet("my-routes")]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public async Task<ActionResult<List<TravelPlanDto>>> GetMyRoutes()
    {
        try
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized(new { message = "User identity not found. Please log in again." });
            }

            var myRoutes = await _travelPlanService.GetMyRoutesAsync(userId);
            return Ok(myRoutes);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while retrieving user's routes.");
            return StatusCode(500, new { message = "An error occurred." });
        }
    }

    [HttpPost]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public async Task<ActionResult<TravelPlanDto>> Create([FromBody] CreateTravelPlanRequest request)
    {
        try
        {
            // Validate request
            if (request == null)
            {
                _logger.LogWarning("Create travel plan request is null");
                return BadRequest(new { message = "Request body is required." });
            }

            if (string.IsNullOrWhiteSpace(request.Title))
            {
                _logger.LogWarning("Create travel plan request missing title");
                return BadRequest(new { message = "Title is required." });
            }

            // Log authentication state
            _logger.LogInformation("=== CREATE TRAVEL PLAN REQUEST ===");
            _logger.LogInformation("Request Title: {Title}, Type: {Type}, Difficulty: {Difficulty}", 
                request.Title, request.Type, request.Difficulty);
            _logger.LogInformation("User authenticated: {IsAuthenticated}", User.Identity?.IsAuthenticated ?? false);
            _logger.LogInformation("Identity name: {IdentityName}", User.Identity?.Name ?? "null");
            _logger.LogInformation("Authentication type: {AuthType}", User.Identity?.AuthenticationType ?? "null");
            
            // Log Authorization header
            var authHeader = Request.Headers["Authorization"].ToString();
            _logger.LogInformation("Authorization header: {AuthHeader}", 
                string.IsNullOrEmpty(authHeader) ? "MISSING" : authHeader.Substring(0, Math.Min(50, authHeader.Length)) + "...");
            
            // Log all claims for debugging
            var allClaims = User.Claims.Select(c => $"{c.Type}={c.Value}").ToList();
            _logger.LogInformation("User claims ({Count}): {Claims}", allClaims.Count, string.Join(", ", allClaims));
            
            // Get user ID from token (user should be authenticated due to Authorize attribute)
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
            
            if (string.IsNullOrEmpty(userId))
            {
                _logger.LogError("User ID not found in token claims. IsAuthenticated: {IsAuth}, Claims: {Claims}", 
                    User.Identity?.IsAuthenticated ?? false,
                    string.Join(", ", User.Claims.Select(c => $"{c.Type}={c.Value}")));
                return Unauthorized(new { message = "User identity not found. Please log in again." });
            }

            _logger.LogInformation("Creating travel plan for user: {UserId}", userId);
            var travelPlan = await _travelPlanService.CreateAsync(request, userId);
            _logger.LogInformation("Travel plan created successfully: {TravelPlanId}", travelPlan.TravelPlanID);
            return CreatedAtAction(nameof(GetById), new { id = travelPlan.TravelPlanID }, travelPlan);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while creating travel plan: {Message}", ex.Message);
            _logger.LogError(ex, "Stack trace: {StackTrace}", ex.StackTrace);
            
            var errorResponse = new { 
                message = "An error occurred while saving the route.", 
                error = ex.Message
            };
            
            if (_environment.IsDevelopment())
            {
                return StatusCode(500, new { 
                    message = errorResponse.message, 
                    error = errorResponse.error,
                    details = ex.ToString(),
                    innerException = ex.InnerException?.Message
                });
            }
            
            return StatusCode(500, errorResponse);
        }
    }

    [HttpPut("{id}")]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public async Task<ActionResult<TravelPlanDto>> Update(int id, [FromBody] CreateTravelPlanRequest request)
    {
        try
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized(new { message = "User identity not found." });
            }

            // Check if user is admin
            var isAdmin = User.IsInRole("Admin");

            _logger.LogInformation("Update endpoint called for TravelPlanID: {Id} by UserID: {UserId}, IsAdmin: {IsAdmin}", id, userId, isAdmin);
            var travelPlan = await _travelPlanService.UpdateAsync(id, request, userId, isAdmin);
            if (travelPlan == null)
            {
                _logger.LogWarning("Update failed: TravelPlanID {Id} not found or user {UserId} doesn't have permission", id, userId);
                return NotFound(new { message = "Travel plan not found or you do not have permission to edit." });
            }

            _logger.LogInformation("Travel plan updated successfully: TravelPlanID {Id} by UserID: {UserId}", id, userId);
            return Ok(travelPlan);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while updating travel plan.");
            return StatusCode(500, new { message = "An error occurred." });
        }
    }

    [HttpDelete("{id}")]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public async Task<ActionResult> Delete(int id)
    {
        try
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
            if (string.IsNullOrEmpty(userId))
            {
                _logger.LogWarning("User ID not found in token claims for Delete endpoint.");
                return Unauthorized(new { message = "User identity not found." });
            }

            // Check if user is admin
            var isAdmin = User.IsInRole("Admin");

            _logger.LogInformation("Delete endpoint called for TravelPlanID: {Id} by UserID: {UserId}, IsAdmin: {IsAdmin}", id, userId, isAdmin);
            var result = await _travelPlanService.DeleteAsync(id, userId, isAdmin);
            if (!result)
            {
                _logger.LogWarning("Delete failed: TravelPlanID {Id} not found or user {UserId} doesn't have permission", id, userId);
                return NotFound(new { message = "Travel plan not found or you do not have permission to delete." });
            }

            _logger.LogInformation("Travel plan deleted successfully: TravelPlanID {Id} by UserID: {UserId}", id, userId);
            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while deleting travel plan.");
            return StatusCode(500, new { message = "An error occurred." });
        }
    }

    /// <summary>
    /// Get feed of travel plans from followed users
    /// </summary>
    [HttpGet("feed")]
    [ProducesResponseType(typeof(List<TravelPlanDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<List<TravelPlanDto>>> GetFeed([FromQuery] int skip = 0, [FromQuery] int take = 20)
    {
        try
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value 
                        ?? User.FindFirst("sub")?.Value;

            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized(new { message = "User ID not found in token." });
            }

            var query = new GetFeedQuery
            {
                UserId = userId,
                Skip = skip,
                Take = take
            };

            var feed = await _mediator.Send(query);
            return Ok(feed);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while retrieving feed.");
            return StatusCode(500, new { message = "An error occurred." });
        }
    }

    /// <summary>
    /// Get comprehensive activity feed with all types of activities from followed users
    /// </summary>
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [HttpGet("activity-feed")]
    [ProducesResponseType(typeof(List<ActivityFeedItemDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<List<ActivityFeedItemDto>>> GetActivityFeed([FromQuery] int skip = 0, [FromQuery] int take = 20)
    {
        try
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value 
                        ?? User.FindFirst("sub")?.Value;

            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized(new { message = "User ID not found in token." });
            }

            var query = new GetActivityFeedQuery
            {
                UserId = userId,
                Skip = skip,
                Take = take
            };

            var feed = await _mediator.Send(query);
            return Ok(feed);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while retrieving activity feed.");
            return StatusCode(500, new { message = "An error occurred." });
        }
    }

    [HttpPost("{id:int}/cover-image")]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public async Task<ActionResult<UploadImageResponse>> UploadCoverImage(int id, IFormFile file)
    {
        try
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized(new { message = "User ID not found in token." });
            }

            var imageUrl = await _travelPlanService.UploadCoverImageAsync(id, userId, file);
            if (imageUrl == null)
            {
                return NotFound(new { message = "Travel plan not found or you do not have permission." });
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
            _logger.LogError(ex, "Error occurred while uploading cover image.");
            return StatusCode(500, new { message = "An error occurred." });
        }
    }
}

public class UploadImageResponse
{
    public string ImageUrl { get; set; } = string.Empty;
}


