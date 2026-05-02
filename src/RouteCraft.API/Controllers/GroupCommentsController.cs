using Microsoft.AspNetCore.Mvc;
using RouteCraft.Application.Common.Interfaces.Services;
using RouteCraft.Application.DTOs;

namespace RouteCraft.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GroupCommentsController : ControllerBase
{
    private readonly IGroupCommentService _groupCommentService;
    private readonly ILogger<GroupCommentsController> _logger;

    public GroupCommentsController(
        IGroupCommentService groupCommentService,
        ILogger<GroupCommentsController> logger)
    {
        _groupCommentService = groupCommentService;
        _logger = logger;
    }

    /// <summary>
    /// Add a comment to a group
    /// </summary>
    /// <param name="createCommentDto">Comment creation data</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Created comment</returns>
    [HttpPost]
    [ProducesResponseType(typeof(GroupCommentDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<GroupCommentDto>> AddComment(
        [FromBody] CreateGroupCommentDto createCommentDto,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var comment = await _groupCommentService.AddCommentAsync(createCommentDto, cancellationToken);
            return CreatedAtAction(nameof(GetCommentsByGroupId), new { groupId = comment.GroupID }, comment);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Failed to add group comment: {Message}", ex.Message);
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error adding group comment");
            return StatusCode(500, new { message = "An error occurred while adding the comment." });
        }
    }

    /// <summary>
    /// Get all comments for a group
    /// </summary>
    /// <param name="groupId">Group ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of comments</returns>
    [HttpGet("group/{groupId}")]
    [ProducesResponseType(typeof(IEnumerable<GroupCommentDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IEnumerable<GroupCommentDto>>> GetCommentsByGroupId(
        int groupId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var comments = await _groupCommentService.GetCommentsByGroupIdAsync(groupId, cancellationToken);
            return Ok(comments);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Failed to retrieve group comments: {Message}", ex.Message);
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error retrieving group comments: GroupId={GroupId}", groupId);
            return StatusCode(500, new { message = "An error occurred while retrieving group comments." });
        }
    }
}

