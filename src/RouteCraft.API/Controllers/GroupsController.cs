using Microsoft.AspNetCore.Mvc;
using RouteCraft.Application.Common.Interfaces.Services;
using RouteCraft.Application.DTOs;

namespace RouteCraft.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GroupsController : ControllerBase
{
    private readonly IGroupService _groupService;
    private readonly ILogger<GroupsController> _logger;

    public GroupsController(IGroupService groupService, ILogger<GroupsController> logger)
    {
        _groupService = groupService;
        _logger = logger;
    }

    /// <summary>
    /// Create a new group
    /// </summary>
    /// <param name="createGroupDto">Group creation data</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Created group</returns>
    [HttpPost]
    [ProducesResponseType(typeof(GroupDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<GroupDto>> CreateGroup(
        [FromBody] CreateGroupDto createGroupDto,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var group = await _groupService.CreateGroupAsync(createGroupDto, cancellationToken);
            return CreatedAtAction(nameof(GetGroupById), new { id = group.GroupID }, group);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Failed to create group: {Message}", ex.Message);
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error creating group");
            return StatusCode(500, new { message = "An error occurred while creating the group." });
        }
    }

    /// <summary>
    /// Get a group by ID
    /// </summary>
    /// <param name="id">Group ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Group details</returns>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(GroupDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<GroupDto>> GetGroupById(
        int id,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var group = await _groupService.GetGroupByIdAsync(id, cancellationToken);
            
            if (group == null)
            {
                return NotFound(new { message = $"Group with ID {id} not found." });
            }

            return Ok(group);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error retrieving group: {GroupId}", id);
            return StatusCode(500, new { message = "An error occurred while retrieving the group." });
        }
    }

    /// <summary>
    /// Get all groups
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of groups</returns>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<GroupDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IEnumerable<GroupDto>>> GetAllGroups(
        CancellationToken cancellationToken = default)
    {
        try
        {
            var groups = await _groupService.GetAllGroupsAsync(cancellationToken);
            return Ok(groups);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error retrieving all groups");
            return StatusCode(500, new { message = "An error occurred while retrieving groups." });
        }
    }

    /// <summary>
    /// Join a group
    /// </summary>
    /// <param name="groupId">Group ID</param>
    /// <param name="userId">User ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Success status</returns>
    [HttpPost("{groupId}/join")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult> JoinGroup(
        int groupId,
        [FromQuery] string userId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var result = await _groupService.JoinGroupAsync(userId, groupId, cancellationToken);
            
            if (result)
            {
                return Ok(new { message = "Successfully joined the group." });
            }

            return BadRequest(new { message = "Failed to join the group." });
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Failed to join group: {Message}", ex.Message);
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error joining group: GroupId={GroupId}, UserId={UserId}", groupId, userId);
            return StatusCode(500, new { message = "An error occurred while joining the group." });
        }
    }

    /// <summary>
    /// Leave a group
    /// </summary>
    /// <param name="groupId">Group ID</param>
    /// <param name="userId">User ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Success status</returns>
    [HttpPost("{groupId}/leave")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult> LeaveGroup(
        int groupId,
        [FromQuery] string userId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var result = await _groupService.LeaveGroupAsync(userId, groupId, cancellationToken);
            
            if (result)
            {
                return Ok(new { message = "Successfully left the group." });
            }

            return BadRequest(new { message = "User is not a member of this group." });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error leaving group: GroupId={GroupId}, UserId={UserId}", groupId, userId);
            return StatusCode(500, new { message = "An error occurred while leaving the group." });
        }
    }

    /// <summary>
    /// Get all members of a group
    /// </summary>
    /// <param name="groupId">Group ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of group members</returns>
    [HttpGet("{groupId}/members")]
    [ProducesResponseType(typeof(IEnumerable<UserGroupDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IEnumerable<UserGroupDto>>> GetGroupMembers(
        int groupId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var members = await _groupService.GetGroupMembersAsync(groupId, cancellationToken);
            return Ok(members);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error retrieving group members: GroupId={GroupId}", groupId);
            return StatusCode(500, new { message = "An error occurred while retrieving group members." });
        }
    }
}

