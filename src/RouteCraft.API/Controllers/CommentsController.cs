using MediatR;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RouteCraft.Application.DTOs;
using RouteCraft.Application.Features.Comments.Commands;
using RouteCraft.Application.Features.Comments.Queries;

namespace RouteCraft.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CommentsController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<CommentsController> _logger;

    public CommentsController(IMediator mediator, ILogger<CommentsController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Get all approved comments for a travel plan
    /// </summary>
    [HttpGet("travel-plan/{travelPlanId}")]
    [ProducesResponseType(typeof(List<TravelPlanCommentDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<List<TravelPlanCommentDto>>> GetTravelPlanComments(int travelPlanId)
    {
        var query = new GetTravelPlanCommentsQuery { TravelPlanID = travelPlanId };
        var comments = await _mediator.Send(query);
        return Ok(comments);
    }

    /// <summary>
    /// Create a new comment for a travel plan (with automatic toxicity analysis)
    /// </summary>
    [HttpPost("travel-plan")]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ProducesResponseType(typeof(TravelPlanCommentDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<TravelPlanCommentDto>> CreateTravelPlanComment(
        [FromBody] CreateTravelPlanCommentDto dto)
    {
        try
        {
            // Get UserId from JWT token claims
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value 
                         ?? User.FindFirst("sub")?.Value;

            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized(new { message = "User ID not found in token." });
            }

            var command = new CreateTravelPlanCommentCommand
            {
                Text = dto.Text,
                TravelPlanID = dto.TravelPlanID,
                UserId = userId
            };

            var comment = await _mediator.Send(command);
            return CreatedAtAction(
                nameof(GetTravelPlanComments), 
                new { travelPlanId = comment.TravelPlanID }, 
                comment);
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogWarning("Unauthorized access attempt: {Message}", ex.Message);
            return Unauthorized(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning("Invalid operation: {Message}", ex.Message);
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating comment");
            return StatusCode(500, new { message = "An error occurred while creating the comment." });
        }
    }

    /// <summary>
    /// Get all approved comments for a group
    /// </summary>
    [HttpGet("group/{groupId}")]
    [ProducesResponseType(typeof(List<GroupCommentDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<List<GroupCommentDto>>> GetGroupComments(int groupId)
    {
        var query = new GetGroupCommentsQuery { GroupID = groupId };
        var comments = await _mediator.Send(query);
        return Ok(comments);
    }

    /// <summary>
    /// Create a new comment for a group (with automatic toxicity analysis)
    /// </summary>
    [HttpPost("group")]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ProducesResponseType(typeof(GroupCommentDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<GroupCommentDto>> CreateGroupComment(
        [FromBody] CreateGroupCommentDto dto)
    {
        // Get UserId from JWT token claims
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value 
                     ?? User.FindFirst("sub")?.Value;

        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized(new { message = "User ID not found in token." });
        }

        var command = new CreateGroupCommentCommand
        {
            Text = dto.Text,
            GroupID = dto.GroupID,
            UserId = userId
        };

        var comment = await _mediator.Send(command);
        return CreatedAtAction(
            nameof(GetGroupComments), 
            new { groupId = comment.GroupID }, 
            comment);
    }
}

