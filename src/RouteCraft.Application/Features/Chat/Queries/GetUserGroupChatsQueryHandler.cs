using MediatR;
using Microsoft.EntityFrameworkCore;
using RouteCraft.Application.Common.Interfaces;
using RouteCraft.Application.DTOs.Chat;
using RouteCraft.Domain.Enums;

namespace RouteCraft.Application.Features.Chat.Queries;

public class GetUserGroupChatsQueryHandler : IRequestHandler<GetUserGroupChatsQuery, List<GroupChatDto>>
{
    private readonly IApplicationDbContext _context;

    public GetUserGroupChatsQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<GroupChatDto>> Handle(GetUserGroupChatsQuery request, CancellationToken cancellationToken)
    {
        // Get group chats where user is a participant
        var groupChats = await _context.GroupChatParticipants
            .Include(p => p.GroupChat)
                .ThenInclude(gc => gc.Group)
            .Where(p => p.UserId == request.UserId && !p.HasLeft && !p.GroupChat.IsDeleted)
            .Select(p => p.GroupChat)
            .ToListAsync(cancellationToken);

        var result = new List<GroupChatDto>();

        foreach (var groupChat in groupChats)
        {
            // Get participant count
            var participantCount = await _context.GroupChatParticipants
                .CountAsync(p => p.GroupChatID == groupChat.GroupChatID && !p.HasLeft, cancellationToken);

            // Get unread count
            var unreadCount = await _context.ChatMessages
                .CountAsync(m => m.GroupChatId == groupChat.GroupChatID && 
                               !m.IsRead && 
                               m.SenderId != request.UserId &&
                               !m.IsDeleted, cancellationToken);

            // Get last message
            var lastMessage = await _context.ChatMessages
                .Include(m => m.Sender)
                .Where(m => m.GroupChatId == groupChat.GroupChatID && !m.IsDeleted)
                .OrderByDescending(m => m.SentAt)
                .Select(m => new ChatMessageDto
                {
                    ChatMessageID = m.ChatMessageID,
                    Content = m.Content,
                    SenderId = m.SenderId,
                    SenderName = m.Sender.UserName ?? m.Sender.Email ?? string.Empty,
                    SenderImageUrl = m.Sender.ProfileImageUrl,
                    SentAt = m.SentAt,
                    IsRead = m.IsRead,
                    GroupChatId = m.GroupChatId
                })
                .FirstOrDefaultAsync(cancellationToken);

            // Check if user is admin of the group
            var isUserAdmin = groupChat.Group.CreatorId == request.UserId;

            result.Add(new GroupChatDto
            {
                GroupChatID = groupChat.GroupChatID,
                GroupID = groupChat.GroupID,
                GroupName = groupChat.Group.Name,
                Name = groupChat.Name,
                Description = groupChat.Description,
                ChatType = groupChat.ChatType == GroupChatType.Announcement ? "Announcement" : "Discussion",
                IsAdminOnly = groupChat.IsAdminOnly,
                IsUserAdmin = isUserAdmin,
                CreatedAt = groupChat.CreatedAt,
                ParticipantCount = participantCount,
                UnreadCount = unreadCount,
                LastMessage = lastMessage
            });
        }

        // Sort by last message time (most recent first)
        return result.OrderByDescending(c => c.LastMessage?.SentAt ?? c.CreatedAt).ToList();
    }
}

