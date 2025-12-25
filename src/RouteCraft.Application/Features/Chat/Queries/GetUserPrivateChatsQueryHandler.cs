using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using RouteCraft.Application.Common.Interfaces;
using RouteCraft.Application.DTOs.Chat;

namespace RouteCraft.Application.Features.Chat.Queries;

public class GetUserPrivateChatsQueryHandler : IRequestHandler<GetUserPrivateChatsQuery, List<PrivateChatDto>>
{
    private readonly IApplicationDbContext _context;

    public GetUserPrivateChatsQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<PrivateChatDto>> Handle(GetUserPrivateChatsQuery request, CancellationToken cancellationToken)
    {
        // Get admin user IDs to exclude chats with admin users
        var adminUserIds = new List<string>();
        var adminRole = await _context.Roles.FirstOrDefaultAsync(r => r.Name == "Admin", cancellationToken);
        
        if (adminRole != null)
        {
            adminUserIds = await _context.Set<IdentityUserRole<string>>()
                .Where(ur => ur.RoleId == adminRole.Id)
                .Select(ur => ur.UserId)
                .ToListAsync(cancellationToken);
        }

        var privateChats = await _context.PrivateChats
            .Include(pc => pc.User1)
            .Include(pc => pc.User2)
            .Where(pc => (pc.User1Id == request.UserId || pc.User2Id == request.UserId) && 
                        !pc.IsDeleted &&
                        !adminUserIds.Contains(pc.User1Id) &&
                        !adminUserIds.Contains(pc.User2Id))
            .Select(pc => new PrivateChatDto
            {
                PrivateChatID = pc.PrivateChatID,
                User1Id = pc.User1Id,
                User1Name = pc.User1.UserName ?? pc.User1.Email ?? string.Empty,
                User1ImageUrl = pc.User1.ProfileImageUrl,
                User2Id = pc.User2Id,
                User2Name = pc.User2.UserName ?? pc.User2.Email ?? string.Empty,
                User2ImageUrl = pc.User2.ProfileImageUrl,
                CreatedAt = pc.CreatedAt
            })
            .ToListAsync(cancellationToken);

        var result = new List<PrivateChatDto>();

        foreach (var chat in privateChats)
        {
            // Get unread count
            var unreadCount = await _context.ChatMessages
                .CountAsync(m => m.PrivateChatId == chat.PrivateChatID && 
                               !m.IsRead && 
                               m.SenderId != request.UserId &&
                               !m.IsDeleted, cancellationToken);

            // Get last message
            var lastMessage = await _context.ChatMessages
                .Include(m => m.Sender)
                .Where(m => m.PrivateChatId == chat.PrivateChatID && !m.IsDeleted)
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
                    PrivateChatId = m.PrivateChatId
                })
                .FirstOrDefaultAsync(cancellationToken);

            // Determine other user
            var otherUser = chat.User1Id == request.UserId ? chat.User2Name : chat.User1Name;
            var otherUserId = chat.User1Id == request.UserId ? chat.User2Id : chat.User1Id;
            var otherUserImageUrl = chat.User1Id == request.UserId ? chat.User2ImageUrl : chat.User1ImageUrl;

            result.Add(new PrivateChatDto
            {
                PrivateChatID = chat.PrivateChatID,
                User1Id = chat.User1Id,
                User1Name = chat.User1Name,
                User1ImageUrl = chat.User1ImageUrl,
                User2Id = chat.User2Id,
                User2Name = chat.User2Name,
                User2ImageUrl = chat.User2ImageUrl,
                CreatedAt = chat.CreatedAt,
                UnreadCount = unreadCount,
                LastMessage = lastMessage,
                OtherUser = new PrivateChatUserDto
                {
                    UserId = otherUserId,
                    UserName = otherUser,
                    ImageUrl = otherUserImageUrl
                }
            });
        }

        // Sort by last message time (most recent first)
        return result.OrderByDescending(c => c.LastMessage?.SentAt ?? c.CreatedAt).ToList();
    }
}

