using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using RouteCraft.Application.DTOs;
using RouteCraft.Application.Features.Comments.Commands;
using RouteCraft.Application.Features.Comments.Queries;
using RouteCraft.Application.Features.Admin.Queries;
using RouteCraft.Application.Features.Admin.Commands;
using RouteCraft.Domain.Entities;
using RouteCraft.Domain.Enums;
using System.Security.Claims;

namespace RouteCraft.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = "Admin")]
public class AdminController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<AdminController> _logger;

    public AdminController(IMediator mediator, ILogger<AdminController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Get admin dashboard statistics
    /// </summary>
    [HttpGet("stats")]
    [ProducesResponseType(typeof(AdminStatsDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<AdminStatsDto>> GetStats()
    {
        // Log user info for debugging
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var userRoles = User.Claims
            .Where(c => c.Type == ClaimTypes.Role)
            .Select(c => c.Value)
            .ToList();
        
        _logger.LogInformation("Admin Stats endpoint called by UserId: {UserId}, Roles: {Roles}", 
            userId, string.Join(", ", userRoles));
        
        var query = new GetAdminStatsQuery();
        var stats = await _mediator.Send(query);
        return Ok(stats);
    }

    /// <summary>
    /// Get all pending comments that need moderation
    /// </summary>
    [HttpGet("comments/pending")]
    [ProducesResponseType(typeof(List<PendingCommentDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<List<PendingCommentDto>>> GetPendingComments()
    {
        var query = new GetPendingCommentsQuery();
        var comments = await _mediator.Send(query);
        return Ok(comments);
    }

    /// <summary>
    /// Approve a pending comment
    /// </summary>
    [HttpPut("comments/{commentId}/approve")]
    [ProducesResponseType(typeof(PendingCommentDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<PendingCommentDto>> ApproveComment(
        int commentId,
        [FromQuery] string commentType)
    {
        var command = new UpdateCommentStatusCommand
        {
            CommentID = commentId,
            CommentType = commentType,
            NewStatus = CommentStatus.Approved
        };

        try
        {
            var updatedComment = await _mediator.Send(command);
            _logger.LogInformation("Comment {CommentId} of type {CommentType} approved by admin {AdminId}", 
                commentId, commentType, User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            return Ok(updatedComment);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Reject a pending comment
    /// </summary>
    [HttpPut("comments/{commentId}/reject")]
    [ProducesResponseType(typeof(PendingCommentDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<PendingCommentDto>> RejectComment(
        int commentId,
        [FromQuery] string commentType)
    {
        var command = new UpdateCommentStatusCommand
        {
            CommentID = commentId,
            CommentType = commentType,
            NewStatus = CommentStatus.Rejected
        };

        try
        {
            var updatedComment = await _mediator.Send(command);
            _logger.LogInformation("Comment {CommentId} of type {CommentType} rejected by admin {AdminId}", 
                commentId, commentType, User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            return Ok(updatedComment);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Get all comments with optional filters
    /// </summary>
    [HttpGet("comments/all")]
    [ProducesResponseType(typeof(List<PendingCommentDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<List<PendingCommentDto>>> GetAllComments(
        [FromQuery] string? status,
        [FromQuery] string? commentType)
    {
        CommentStatus? statusEnum = null;
        if (!string.IsNullOrEmpty(status) && Enum.TryParse<CommentStatus>(status, true, out var parsedStatus))
        {
            statusEnum = parsedStatus;
        }

        var query = new GetAllCommentsQuery
        {
            Status = statusEnum,
            CommentType = commentType
        };
        var comments = await _mediator.Send(query);
        return Ok(comments);
    }

    /// <summary>
    /// Get all users with optional filters
    /// </summary>
    [HttpGet("users")]
    [ProducesResponseType(typeof(List<UserManagementDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<List<UserManagementDto>>> GetAllUsers(
        [FromQuery] bool? isActive)
    {
        var query = new GetAllUsersQuery
        {
            IsActive = isActive
        };
        var users = await _mediator.Send(query);
        return Ok(users);
    }

    /// <summary>
    /// Update user active status
    /// </summary>
    [HttpPut("users/{userId}/status")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateUserStatus(
        string userId,
        [FromBody] UpdateUserStatusRequest request)
    {
        var command = new UpdateUserStatusCommand
        {
            UserId = userId,
            IsActive = request.IsActive
        };

        var result = await _mediator.Send(command);
        if (!result)
        {
            return NotFound(new { message = "User not found." });
        }

        _logger.LogInformation("User {UserId} status updated to {IsActive} by admin {AdminId}", 
            userId, request.IsActive, User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
        return NoContent();
    }
}

public class UpdateUserStatusRequest
{
    public bool IsActive { get; set; }
}
