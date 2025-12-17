using MediatR;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using RouteCraft.Application.DTOs.TravelPlan;
using RouteCraft.Application.Features.TravelPlan.Queries;
using RouteCraft.API.Services;
using RouteCraft.Domain.Entities;
using System.Security.Claims;
using Microsoft.Extensions.Hosting;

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
            List<TravelPlanDto> travelPlans;
            
            if (type.HasValue)
            {
                // Filter by route type with optional search
                travelPlans = await _travelPlanService.GetByTypeAsync(type.Value, search);
            }
            else
            {
                // Get all travel plans
                travelPlans = await _travelPlanService.GetAllAsync();
            }
            
            return Ok(travelPlans);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Travel plan listesi alınırken hata oluştu.");
            return StatusCode(500, new { message = "Bir hata oluştu." });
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
                return NotFound(new { message = "Rota planı bulunamadı." });
            }

            return Ok(travelPlan);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Travel plan alınırken hata oluştu.");
            return StatusCode(500, new { message = "Bir hata oluştu." });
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
            
            // Kullanıcı ID'sini token'dan al (Authorize attribute sayesinde kullanıcı authenticated olmalı)
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
            
            if (string.IsNullOrEmpty(userId))
            {
                _logger.LogError("User ID not found in token claims. IsAuthenticated: {IsAuth}, Claims: {Claims}", 
                    User.Identity?.IsAuthenticated ?? false,
                    string.Join(", ", User.Claims.Select(c => $"{c.Type}={c.Value}")));
                return Unauthorized(new { message = "Kullanıcı kimliği bulunamadı. Lütfen tekrar giriş yapın." });
            }

            _logger.LogInformation("Creating travel plan for user: {UserId}", userId);
            var travelPlan = await _travelPlanService.CreateAsync(request, userId);
            _logger.LogInformation("Travel plan created successfully: {TravelPlanId}", travelPlan.TravelPlanID);
            return CreatedAtAction(nameof(GetById), new { id = travelPlan.TravelPlanID }, travelPlan);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Travel plan oluşturulurken hata oluştu: {Message}", ex.Message);
            _logger.LogError(ex, "Stack trace: {StackTrace}", ex.StackTrace);
            
            var errorResponse = new { 
                message = "Rota kaydedilirken bir hata oluştu.", 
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
    public async Task<ActionResult<TravelPlanDto>> Update(int id, [FromBody] CreateTravelPlanRequest request)
    {
        try
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized(new { message = "Kullanıcı kimliği bulunamadı." });
            }

            var travelPlan = await _travelPlanService.UpdateAsync(id, request, userId);
            if (travelPlan == null)
            {
                return NotFound(new { message = "Rota planı bulunamadı veya düzenleme yetkiniz yok." });
            }

            return Ok(travelPlan);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Travel plan güncellenirken hata oluştu.");
            return StatusCode(500, new { message = "Bir hata oluştu." });
        }
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(int id)
    {
        try
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized(new { message = "Kullanıcı kimliği bulunamadı." });
            }

            var result = await _travelPlanService.DeleteAsync(id, userId);
            if (!result)
            {
                return NotFound(new { message = "Rota planı bulunamadı veya silme yetkiniz yok." });
            }

            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Travel plan silinirken hata oluştu.");
            return StatusCode(500, new { message = "Bir hata oluştu." });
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
            _logger.LogError(ex, "Feed alınırken hata oluştu.");
            return StatusCode(500, new { message = "Bir hata oluştu." });
        }
    }
}


