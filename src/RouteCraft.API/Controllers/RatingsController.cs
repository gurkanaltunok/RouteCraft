using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RouteCraft.Application.DTOs;
using RouteCraft.Application.Features.Ratings.Commands;
using RouteCraft.Application.Features.Ratings.Queries;
using System.Security.Claims;

namespace RouteCraft.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RatingsController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<RatingsController> _logger;

    public RatingsController(IMediator mediator, ILogger<RatingsController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Get all ratings for a travel plan
    /// </summary>
    [HttpGet("travel-plan/{travelPlanId}")]
    [ProducesResponseType(typeof(List<TravelPlanRatingDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<List<TravelPlanRatingDto>>> GetTravelPlanRatings(int travelPlanId)
    {
        var query = new GetTravelPlanRatingsQuery { TravelPlanID = travelPlanId };
        var ratings = await _mediator.Send(query);
        return Ok(ratings);
    }

    /// <summary>
    /// Get current user's rating for a travel plan
    /// </summary>
    [HttpGet("travel-plan/{travelPlanId}/user")]
    [Authorize]
    [ProducesResponseType(typeof(TravelPlanRatingDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<TravelPlanRatingDto>> GetUserRatingForTravelPlan(int travelPlanId)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value 
                     ?? User.FindFirst("sub")?.Value;

        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized(new { message = "User ID not found in token." });
        }

        var query = new GetUserRatingForTravelPlanQuery 
        { 
            TravelPlanID = travelPlanId,
            UserId = userId
        };
        
        var rating = await _mediator.Send(query);
        
        if (rating == null)
        {
            return NotFound(new { message = "Rating not found." });
        }

        return Ok(rating);
    }

    /// <summary>
    /// Create a new rating for a travel plan
    /// </summary>
    [HttpPost("travel-plan")]
    [Authorize]
    [ProducesResponseType(typeof(TravelPlanRatingDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<TravelPlanRatingDto>> CreateTravelPlanRating(
        [FromBody] CreateTravelPlanRatingDto dto)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value 
                     ?? User.FindFirst("sub")?.Value;

        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized(new { message = "User ID not found in token." });
        }

        var command = new CreateTravelPlanRatingCommand
        {
            TravelPlanID = dto.TravelPlanID,
            Stars = dto.Stars,
            UserId = userId
        };

        var rating = await _mediator.Send(command);
        return CreatedAtAction(
            nameof(GetTravelPlanRatings), 
            new { travelPlanId = rating.TravelPlanID }, 
            rating);
    }

    /// <summary>
    /// Update an existing rating
    /// </summary>
    [HttpPut("{ratingId}")]
    [Authorize]
    [ProducesResponseType(typeof(TravelPlanRatingDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<TravelPlanRatingDto>> UpdateTravelPlanRating(
        int ratingId,
        [FromBody] UpdateTravelPlanRatingDto dto)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value 
                     ?? User.FindFirst("sub")?.Value;

        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized(new { message = "User ID not found in token." });
        }

        var command = new UpdateTravelPlanRatingCommand
        {
            RatingID = ratingId,
            Stars = dto.Stars,
            UserId = userId
        };

        var rating = await _mediator.Send(command);
        return Ok(rating);
    }

    /// <summary>
    /// Delete a rating (soft delete)
    /// </summary>
    [HttpDelete("{ratingId}")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> DeleteTravelPlanRating(int ratingId)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value 
                     ?? User.FindFirst("sub")?.Value;

        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized(new { message = "User ID not found in token." });
        }

        var command = new DeleteTravelPlanRatingCommand
        {
            RatingID = ratingId,
            UserId = userId
        };

        await _mediator.Send(command);
        return NoContent();
    }
}

