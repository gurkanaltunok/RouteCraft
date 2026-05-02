using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RouteCraft.Application.Common.Interfaces.Services;
using RouteCraft.Application.DTOs;
using RouteCraft.Application.Features.Groups.Queries;
using System.Security.Claims; // Token'dan ID okumak için gerekli

namespace RouteCraft.API.Controllers;

using Microsoft.AspNetCore.Authentication.JwtBearer; // Don't forget to add this namespace

[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)] // <-- THIS IS THE SOLUTION
[Route("api/[controller]")]
[ApiController]
public class GroupsController : ControllerBase
{
    private readonly IGroupService _groupService;
    private readonly IMediator _mediator;
    private readonly ILogger<GroupsController> _logger;

    public GroupsController(IGroupService groupService, IMediator mediator, ILogger<GroupsController> logger)
    {
        _groupService = groupService;
        _mediator = mediator;
        _logger = logger;
    }

    // POST: api/Groups
    [HttpPost]
    public async Task<ActionResult<GroupDto>> CreateGroup([FromBody] CreateGroupDto createGroupDto)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        try
        {
            var group = await _groupService.CreateGroupAsync(createGroupDto, userId);
            return CreatedAtAction(nameof(GetGroupById), new { id = group.GroupID }, group);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating group");
            return BadRequest(new { message = ex.Message });
        }
    }

    // GET: api/Groups
    [HttpGet]
    public async Task<ActionResult<IEnumerable<GroupDto>>> GetAllGroups()
    {
        try
        {
            var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            _logger.LogInformation("GetAllGroups endpoint called for user {UserId}", currentUserId);
            var groups = await _groupService.GetAllGroupsAsync(currentUserId);
            _logger.LogInformation("GetAllGroups returned {Count} groups", groups.Count());
            return Ok(groups);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting all groups: {Message}", ex.Message);
            return StatusCode(500, new { message = "An error occurred while loading groups.", error = ex.Message });
        }
    }

    // GET: api/Groups/5
    [HttpGet("{id}")]
    public async Task<ActionResult<GroupDto>> GetGroupById(int id)
    {
        try
        {
            var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var group = await _groupService.GetGroupByIdAsync(id, currentUserId);
            if (group == null) return NotFound(new { message = "Group not found or you don't have permission to view it" });
            return Ok(group);
        }
        catch (Exception ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    // POST: api/Groups/5/join
    [HttpPost("{id}/join")]
    public async Task<IActionResult> JoinGroup(int id)
    {
        // SECURITY UPDATE: We get UserId from TOKEN, not from parameter.
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        
        if (string.IsNullOrEmpty(userId)) return Unauthorized();

        try
        {
            var result = await _groupService.JoinGroupAsync(userId, id);
            if (!result) return BadRequest(new { message = "Already a member or failed to join." });
            
            return Ok(new { message = "Successfully joined the group." });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // POST: api/Groups/5/leave
    [HttpPost("{id}/leave")]
    public async Task<IActionResult> LeaveGroup(int id)
    {
        // SECURITY UPDATE: We get UserId from TOKEN, not from parameter.
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (string.IsNullOrEmpty(userId)) return Unauthorized();

        try
        {
            var result = await _groupService.LeaveGroupAsync(userId, id);
            if (!result) return BadRequest(new { message = "Not a member or failed to leave." });

            return Ok(new { message = "Successfully left the group." });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // GET: api/Groups/5/members
    [HttpGet("{id}/members")]
    public async Task<ActionResult<IEnumerable<UserGroupDto>>> GetGroupMembers(int id)
    {
        try
        {
            var members = await _groupService.GetGroupMembersAsync(id);
            return Ok(members);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // POST: api/Groups/5/invite
    [HttpPost("{id}/invite")]
    public async Task<IActionResult> InviteUserToGroup(int id, [FromBody] InviteUserRequest request)
    {
        var inviterUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        
        if (string.IsNullOrEmpty(inviterUserId)) return Unauthorized();
        if (string.IsNullOrEmpty(request.UserId)) return BadRequest(new { message = "User ID is required." });

        try
        {
            var result = await _groupService.InviteUserToGroupAsync(inviterUserId, request.UserId, id);
            if (!result) return BadRequest(new { message = "Failed to send invitation. User might already be a member or already invited." });
            
            return Ok(new { message = "Invitation sent successfully." });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error inviting user to group");
            return BadRequest(new { message = ex.Message });
        }
    }

    // POST: api/Groups/accept-invitation
    [HttpPost("accept-invitation")]
    public async Task<IActionResult> AcceptInvitation([FromBody] AcceptInvitationRequest request)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        
        if (string.IsNullOrEmpty(userId)) return Unauthorized();

        try
        {
            var result = await _groupService.AcceptGroupInvitationAsync(userId, request.NotificationId);
            if (!result) return BadRequest(new { message = "Failed to accept invitation." });
            
            return Ok(new { message = "Successfully joined the group." });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error accepting group invitation");
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Get groups where the current user is a member
    /// </summary>
    [HttpGet("my-groups")]
    [ProducesResponseType(typeof(List<GroupDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<List<GroupDto>>> GetMyGroups()
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        try
        {
            var query = new GetUserGroupsQuery { UserId = userId };
            var groups = await _mediator.Send(query);
            return Ok(groups);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting user groups");
            return StatusCode(500, new { message = "An error occurred while loading your groups." });
        }
    }

    /// <summary>
    /// Delete a group (only creator or admin can delete)
    /// </summary>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> DeleteGroup(int id)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        try
        {
            // Check if user is admin
            var isAdmin = User.IsInRole("Admin");
            
            _logger.LogInformation("DeleteGroup endpoint called for GroupID: {Id} by UserID: {UserId}, IsAdmin: {IsAdmin}", id, userId, isAdmin);
            var result = await _groupService.DeleteGroupAsync(userId, id, isAdmin);
            if (!result)
            {
                _logger.LogWarning("DeleteGroup failed: GroupID {Id} not found or user {UserId} doesn't have permission", id, userId);
                return BadRequest(new { message = "Failed to delete group. You may not have permission or the group may not exist." });
            }

            _logger.LogInformation("Group deleted successfully: GroupID {Id} by UserID: {UserId}", id, userId);
            return Ok(new { message = "Group deleted successfully." });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting group");
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Reject a group invitation
    /// </summary>
    [HttpPost("reject-invitation")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> RejectInvitation([FromBody] RejectInvitationRequest request)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        
        if (string.IsNullOrEmpty(userId)) return Unauthorized();

        try
        {
            var result = await _groupService.RejectGroupInvitationAsync(userId, request.NotificationId);
            if (!result)
            {
                return BadRequest(new { message = "Failed to reject invitation." });
            }
            
            return Ok(new { message = "Invitation rejected." });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error rejecting group invitation");
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Remove a member from group (only creator can remove)
    /// </summary>
    [HttpDelete("{groupId}/members/{memberId}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> RemoveMember(int groupId, string memberId)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        try
        {
            var result = await _groupService.RemoveMemberFromGroupAsync(userId, memberId, groupId);
            if (!result)
            {
                return BadRequest(new { message = "Failed to remove member. You may not have permission or the member may not exist." });
            }

            return Ok(new { message = "Member removed successfully." });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error removing member from group");
            return BadRequest(new { message = ex.Message });
        }
    }
}

public class RejectInvitationRequest
{
    public int NotificationId { get; set; }
}

public class InviteUserRequest
{
    public string UserId { get; set; } = string.Empty;
}

public class AcceptInvitationRequest
{
    public int NotificationId { get; set; }
}