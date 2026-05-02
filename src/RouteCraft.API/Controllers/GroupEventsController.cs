using MediatR;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RouteCraft.Application.DTOs;
using RouteCraft.Application.Features.GroupEvents.Commands;
using RouteCraft.Application.Features.GroupEvents.Queries;
using System.Security.Claims;

namespace RouteCraft.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
public class GroupEventsController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<GroupEventsController> _logger;

    public GroupEventsController(IMediator mediator, ILogger<GroupEventsController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Get all events for a group
    /// </summary>
    [HttpGet("group/{groupId}")]
    [ProducesResponseType(typeof(List<GroupEventDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<List<GroupEventDto>>> GetGroupEvents(int groupId)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var query = new GetGroupEventsQuery
        {
            GroupID = groupId,
            UserId = userId
        };
        var events = await _mediator.Send(query);
        return Ok(events);
    }

    /// <summary>
    /// Create a new group event
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(GroupEventDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<GroupEventDto>> CreateGroupEvent([FromBody] CreateGroupEventDto createGroupEventDto)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        try
        {
            var command = new CreateGroupEventCommand
            {
                CreateGroupEventDto = createGroupEventDto,
                UserId = userId
            };
            var groupEvent = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetGroupEvents), new { groupId = groupEvent.GroupID }, groupEvent);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Join a group event
    /// </summary>
    [HttpPost("{eventId}/join")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> JoinGroupEvent(int eventId)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        try
        {
            var command = new JoinGroupEventCommand
            {
                GroupEventID = eventId,
                UserId = userId
            };
            var result = await _mediator.Send(command);
            if (!result)
            {
                return BadRequest(new { message = "Already participating in this event." });
            }
            return Ok(new { message = "Successfully joined the event." });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Leave a group event
    /// </summary>
    [HttpPost("{eventId}/leave")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> LeaveGroupEvent(int eventId)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        try
        {
            var command = new LeaveGroupEventCommand
            {
                GroupEventID = eventId,
                UserId = userId
            };
            var result = await _mediator.Send(command);
            if (!result)
            {
                return BadRequest(new { message = "You are not participating in this event." });
            }
            return Ok(new { message = "Successfully left the event." });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Update a group event (only creator can update)
    /// </summary>
    [HttpPut("{eventId}")]
    [ProducesResponseType(typeof(GroupEventDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<GroupEventDto>> UpdateGroupEvent(int eventId, [FromBody] CreateGroupEventDto updateGroupEventDto)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        try
        {
            var command = new UpdateGroupEventCommand
            {
                GroupEventID = eventId,
                UpdateGroupEventDto = updateGroupEventDto,
                UserId = userId
            };
            var groupEvent = await _mediator.Send(command);
            return Ok(groupEvent);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Delete a group event (only creator can delete)
    /// </summary>
    [HttpDelete("{eventId}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> DeleteGroupEvent(int eventId)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        try
        {
            var command = new DeleteGroupEventCommand
            {
                GroupEventID = eventId,
                UserId = userId
            };
            var result = await _mediator.Send(command);
            if (!result)
            {
                return BadRequest(new { message = "Failed to delete event." });
            }
            return Ok(new { message = "Event deleted successfully." });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { message = ex.Message });
        }
    }
}

