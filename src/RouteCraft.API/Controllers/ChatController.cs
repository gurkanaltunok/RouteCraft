using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RouteCraft.Application.DTOs.Chat;
using RouteCraft.Application.Features.Chat.Commands;
using RouteCraft.Application.Features.Chat.Queries;
using System.Security.Claims;

namespace RouteCraft.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ChatController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<ChatController> _logger;

    public ChatController(IMediator mediator, ILogger<ChatController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Send a message to group chat or private chat
    /// </summary>
    [HttpPost("messages")]
    [ProducesResponseType(typeof(ChatMessageDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ChatMessageDto>> SendMessage([FromBody] CreateChatMessageDto dto)
    {
        var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value 
                           ?? User.FindFirst("sub")?.Value;

        if (string.IsNullOrEmpty(currentUserId))
        {
            return Unauthorized(new { message = "User ID not found in token." });
        }

        var command = new SendMessageCommand
        {
            SenderId = currentUserId,
            Content = dto.Content,
            GroupChatId = dto.GroupChatId,
            PrivateChatId = dto.PrivateChatId
        };

        try
        {
            var result = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetGroupChatMessages), new { groupChatId = dto.GroupChatId }, result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Get messages from a group chat
    /// </summary>
    [HttpGet("group/{groupChatId}/messages")]
    [ProducesResponseType(typeof(List<ChatMessageDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<List<ChatMessageDto>>> GetGroupChatMessages(
        int groupChatId, 
        [FromQuery] int? skip = null, 
        [FromQuery] int? take = 50)
    {
        var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value 
                           ?? User.FindFirst("sub")?.Value;

        if (string.IsNullOrEmpty(currentUserId))
        {
            return Unauthorized(new { message = "User ID not found in token." });
        }

        var query = new GetGroupChatMessagesQuery
        {
            GroupChatId = groupChatId,
            UserId = currentUserId,
            Skip = skip,
            Take = take
        };

        try
        {
            var result = await _mediator.Send(query);
            return Ok(result);
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Get messages from a private chat
    /// </summary>
    [HttpGet("private/{privateChatId}/messages")]
    [ProducesResponseType(typeof(List<ChatMessageDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<List<ChatMessageDto>>> GetPrivateChatMessages(
        int privateChatId, 
        [FromQuery] int? skip = null, 
        [FromQuery] int? take = 50)
    {
        var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value 
                           ?? User.FindFirst("sub")?.Value;

        if (string.IsNullOrEmpty(currentUserId))
        {
            return Unauthorized(new { message = "User ID not found in token." });
        }

        var query = new GetPrivateChatMessagesQuery
        {
            PrivateChatId = privateChatId,
            UserId = currentUserId,
            Skip = skip,
            Take = take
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
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Get all private chats for the current user
    /// </summary>
    [HttpGet("private")]
    [ProducesResponseType(typeof(List<PrivateChatDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<List<PrivateChatDto>>> GetUserPrivateChats()
    {
        var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value 
                           ?? User.FindFirst("sub")?.Value;

        if (string.IsNullOrEmpty(currentUserId))
        {
            return Unauthorized(new { message = "User ID not found in token." });
        }

        var query = new GetUserPrivateChatsQuery { UserId = currentUserId };

        try
        {
            var result = await _mediator.Send(query);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting user private chats");
            return StatusCode(500, new { message = "An error occurred." });
        }
    }

    /// <summary>
    /// Get or create a private chat with another user
    /// </summary>
    [HttpPost("private/with/{userId}")]
    [ProducesResponseType(typeof(PrivateChatDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<PrivateChatDto>> GetOrCreatePrivateChat(string userId)
    {
        var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value 
                           ?? User.FindFirst("sub")?.Value;

        if (string.IsNullOrEmpty(currentUserId))
        {
            return Unauthorized(new { message = "User ID not found in token." });
        }

        var query = new GetOrCreatePrivateChatQuery
        {
            User1Id = currentUserId,
            User2Id = userId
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
    /// Get all group chats for the current user
    /// </summary>
    [HttpGet("group")]
    [ProducesResponseType(typeof(List<GroupChatDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<List<GroupChatDto>>> GetUserGroupChats()
    {
        var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value 
                           ?? User.FindFirst("sub")?.Value;

        if (string.IsNullOrEmpty(currentUserId))
        {
            return Unauthorized(new { message = "User ID not found in token." });
        }

        var query = new GetUserGroupChatsQuery { UserId = currentUserId };

        try
        {
            var result = await _mediator.Send(query);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting user group chats");
            return StatusCode(500, new { message = "An error occurred." });
        }
    }
}

