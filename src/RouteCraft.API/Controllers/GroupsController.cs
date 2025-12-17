using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RouteCraft.Application.Common.Interfaces.Services;
using RouteCraft.Application.DTOs;
using System.Security.Claims; // Token'dan ID okumak için gerekli

namespace RouteCraft.API.Controllers;

using Microsoft.AspNetCore.Authentication.JwtBearer; // Bu namespace'i eklemeyi unutma

[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)] // <-- İŞTE ÇÖZÜM BU
[Route("api/[controller]")]
[ApiController]
public class GroupsController : ControllerBase
{
    private readonly IGroupService _groupService;
    private readonly ILogger<GroupsController> _logger;

    public GroupsController(IGroupService groupService, ILogger<GroupsController> logger)
    {
        _groupService = groupService;
        _logger = logger;
    }

    // POST: api/Groups
    [HttpPost]
    public async Task<ActionResult<GroupDto>> CreateGroup([FromBody] CreateGroupDto createGroupDto)
    {
        try
        {
            var group = await _groupService.CreateGroupAsync(createGroupDto);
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
            _logger.LogInformation("GetAllGroups endpoint called");
            var groups = await _groupService.GetAllGroupsAsync();
            _logger.LogInformation("GetAllGroups returned {Count} groups", groups.Count());
            return Ok(groups);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting all groups: {Message}", ex.Message);
            return StatusCode(500, new { message = "Gruplar yüklenirken bir hata oluştu.", error = ex.Message });
        }
    }

    // GET: api/Groups/5
    [HttpGet("{id}")]
    public async Task<ActionResult<GroupDto>> GetGroupById(int id)
    {
        try
        {
            var group = await _groupService.GetGroupByIdAsync(id);
            if (group == null) return NotFound(new { message = "Group not found" });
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
        // GÜVENLİK GÜNCELLEMESİ: UserId'yi parametreden değil, TOKEN'dan alıyoruz.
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
        // GÜVENLİK GÜNCELLEMESİ: UserId'yi parametreden değil, TOKEN'dan alıyoruz.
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
}

public class InviteUserRequest
{
    public string UserId { get; set; } = string.Empty;
}

public class AcceptInvitationRequest
{
    public int NotificationId { get; set; }
}