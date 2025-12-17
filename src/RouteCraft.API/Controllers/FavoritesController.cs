using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using RouteCraft.Application.DTOs;
using RouteCraft.Application.Features.Favorites.Commands;
using RouteCraft.Application.Features.Favorites.Queries;
using System.Security.Claims;

namespace RouteCraft.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
public class FavoritesController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<FavoritesController> _logger;

    public FavoritesController(IMediator mediator, ILogger<FavoritesController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Get all favorites for the current user
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(List<UserFavoriteTripDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<List<UserFavoriteTripDto>>> GetUserFavorites()
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value 
                     ?? User.FindFirst("sub")?.Value;

        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized(new { message = "User ID not found in token." });
        }

        var query = new GetUserFavoritesQuery { UserId = userId };
        var favorites = await _mediator.Send(query);
        return Ok(favorites);
    }

    /// <summary>
    /// Check if a travel plan is in user's favorites
    /// </summary>
    [HttpGet("{travelPlanId}/check")]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<object>> IsFavorite(int travelPlanId)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value 
                     ?? User.FindFirst("sub")?.Value;

        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized(new { message = "User ID not found in token." });
        }

        var query = new IsFavoriteQuery 
        { 
            TravelPlanID = travelPlanId,
            UserId = userId
        };
        
        var isFavorite = await _mediator.Send(query);
        return Ok(new { isFavorite });
    }

    /// <summary>
    /// Add a travel plan to favorites
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(UserFavoriteTripDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<UserFavoriteTripDto>> AddFavorite(
        [FromBody] CreateFavoriteDto dto)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value 
                     ?? User.FindFirst("sub")?.Value;

        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized(new { message = "User ID not found in token." });
        }

        var command = new AddFavoriteCommand
        {
            TravelPlanID = dto.TravelPlanID,
            UserId = userId
        };

        var favorite = await _mediator.Send(command);
        return CreatedAtAction(
            nameof(GetUserFavorites), 
            null, 
            favorite);
    }

    /// <summary>
    /// Remove a travel plan from favorites
    /// </summary>
    [HttpDelete("{travelPlanId}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> RemoveFavorite(int travelPlanId)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value 
                     ?? User.FindFirst("sub")?.Value;

        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized(new { message = "User ID not found in token." });
        }

        var command = new RemoveFavoriteCommand
        {
            TravelPlanID = travelPlanId,
            UserId = userId
        };

        await _mediator.Send(command);
        return NoContent();
    }
}

