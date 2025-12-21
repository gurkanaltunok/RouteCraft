using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using RouteCraft.Application.DTOs.Follow;
using RouteCraft.Application.Features.Follow.Commands;
using RouteCraft.Application.Features.Follow.Queries;
using System.Security.Claims;

namespace RouteCraft.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
public class FollowController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<FollowController> _logger;

    public FollowController(IMediator mediator, ILogger<FollowController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Follow a user
    /// </summary>
    [HttpPost("{userId}/follow")]
    [ProducesResponseType(typeof(UserFollowDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<UserFollowDto>> FollowUser(string userId)
    {
        _logger.LogInformation("FollowUser endpoint called with userId: {UserId}", userId);
        _logger.LogInformation("User authenticated: {IsAuthenticated}", User.Identity?.IsAuthenticated);
        _logger.LogInformation("User claims: {Claims}", string.Join(", ", User.Claims.Select(c => $"{c.Type}={c.Value}")));
        
        var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value 
                           ?? User.FindFirst("sub")?.Value;

        _logger.LogInformation("Extracted currentUserId: {CurrentUserId}", currentUserId ?? "NULL");

        if (string.IsNullOrEmpty(currentUserId))
        {
            _logger.LogWarning("User ID not found in token claims for FollowUser endpoint");
            return Unauthorized(new { message = "User ID not found in token." });
        }

        var command = new FollowUserCommand
        {
            FollowerId = currentUserId,
            FollowingId = userId
        };

        try
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Unfollow a user
    /// </summary>
    [HttpDelete("{userId}/follow")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> UnfollowUser(string userId)
    {
        var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value 
                           ?? User.FindFirst("sub")?.Value;

        if (string.IsNullOrEmpty(currentUserId))
        {
            return Unauthorized(new { message = "User ID not found in token." });
        }

        var command = new UnfollowUserCommand
        {
            FollowerId = currentUserId,
            FollowingId = userId
        };

        try
        {
            await _mediator.Send(command);
            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Get follow status for a user
    /// </summary>
    [HttpGet("{userId}/status")]
    [ProducesResponseType(typeof(FollowStatusDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<FollowStatusDto>> GetFollowStatus(string userId)
    {
        var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value 
                           ?? User.FindFirst("sub")?.Value;

        if (string.IsNullOrEmpty(currentUserId))
        {
            return Unauthorized(new { message = "User ID not found in token." });
        }

        var query = new GetFollowStatusQuery
        {
            CurrentUserId = currentUserId,
            TargetUserId = userId
        };

        var result = await _mediator.Send(query);
        return Ok(result);
    }

    /// <summary>
    /// Get user profile
    /// </summary>
    [HttpGet("{userId}/profile")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(UserProfileSummaryDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<UserProfileSummaryDto>> GetUserProfile(string userId)
    {
        // Try to get current user ID from token, but allow anonymous access
        var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value 
                           ?? User.FindFirst("sub")?.Value;

        var query = new GetUserProfileQuery
        {
            CurrentUserId = currentUserId ?? "",
            TargetUserId = userId
        };

        try
        {
            var result = await _mediator.Send(query);
            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Get followers of a user
    /// </summary>
    [HttpGet("{userId}/followers")]
    [ProducesResponseType(typeof(List<UserFollowDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<List<UserFollowDto>>> GetFollowers(string userId)
    {
        var query = new GetFollowersQuery
        {
            UserId = userId
        };

        var result = await _mediator.Send(query);
        return Ok(result);
    }

    /// <summary>
    /// Get users that a user is following
    /// </summary>
    [HttpGet("{userId}/following")]
    [ProducesResponseType(typeof(List<UserFollowDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<List<UserFollowDto>>> GetFollowing(string userId)
    {
        var query = new GetFollowingQuery
        {
            UserId = userId
        };

        var result = await _mediator.Send(query);
        return Ok(result);
    }

    /// <summary>
    /// Search users by username or email
    /// </summary>
    [HttpGet("search")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(List<UserProfileSummaryDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<List<UserProfileSummaryDto>>> SearchUsers(
        [FromQuery] string q,
        [FromQuery] int skip = 0,
        [FromQuery] int take = 20)
    {
        // Try to get current user ID from token, but allow anonymous access
        var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value 
                           ?? User.FindFirst("sub")?.Value;

        _logger.LogInformation("SearchUsers endpoint called with query: {Query}, skip: {Skip}, take: {Take}, currentUserId: {UserId}", 
            q, skip, take, currentUserId ?? "Anonymous");
        
        var query = new SearchUsersQuery 
        { 
            SearchTerm = q ?? "",
            Skip = skip,
            Take = take,
            CurrentUserId = currentUserId ?? ""
        };
        
        try
        {
            var result = await _mediator.Send(query);
            _logger.LogInformation("SearchUsers returned {Count} results", result.Count);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error searching users: {Message}", ex.Message);
            return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
        }
    }
}

