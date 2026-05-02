using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using RouteCraft.Application.Common.Interfaces;
using RouteCraft.Application.DTOs.Chat;
using RouteCraft.Domain.Entities;

namespace RouteCraft.Application.Features.Chat.Queries;

public class GetOrCreatePrivateChatQueryHandler : IRequestHandler<GetOrCreatePrivateChatQuery, PrivateChatDto>
{
    private readonly IApplicationDbContext _context;

    public GetOrCreatePrivateChatQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<PrivateChatDto> Handle(GetOrCreatePrivateChatQuery request, CancellationToken cancellationToken)
    {
        // Ensure User1Id < User2Id for consistent ordering
        var userId1 = string.Compare(request.User1Id, request.User2Id) < 0 ? request.User1Id : request.User2Id;
        var userId2 = string.Compare(request.User1Id, request.User2Id) < 0 ? request.User2Id : request.User1Id;

        var privateChat = await _context.PrivateChats
            .Include(pc => pc.User1)
            .Include(pc => pc.User2)
            .FirstOrDefaultAsync(pc => 
                ((pc.User1Id == userId1 && pc.User2Id == userId2) ||
                 (pc.User1Id == userId2 && pc.User2Id == userId1)) &&
                !pc.IsDeleted, cancellationToken);

        if (privateChat == null)
        {
            // Create new private chat
            var user1 = await _context.Users.FirstOrDefaultAsync(u => u.Id == userId1, cancellationToken);
            var user2 = await _context.Users.FirstOrDefaultAsync(u => u.Id == userId2, cancellationToken);

            if (user1 == null || user2 == null)
            {
                throw new ArgumentException("User not found.");
            }

            // Check if either user is an admin - prevent creating chat with admin
            var adminRole = await _context.Roles.FirstOrDefaultAsync(r => r.Name == "Admin", cancellationToken);
            if (adminRole != null)
            {
                var isUser1Admin = await _context.Set<IdentityUserRole<string>>()
                    .AnyAsync(ur => ur.UserId == userId1 && ur.RoleId == adminRole.Id, cancellationToken);
                var isUser2Admin = await _context.Set<IdentityUserRole<string>>()
                    .AnyAsync(ur => ur.UserId == userId2 && ur.RoleId == adminRole.Id, cancellationToken);
                
                if (isUser1Admin || isUser2Admin)
                {
                    throw new UnauthorizedAccessException("Cannot create chat with admin users.");
                }
            }

            // Check if users are following each other (both directions required)
            var user1FollowsUser2 = await _context.UserFollows
                .AnyAsync(f => f.FollowerId == userId1 && f.FollowingId == userId2, cancellationToken);

            var user2FollowsUser1 = await _context.UserFollows
                .AnyAsync(f => f.FollowerId == userId2 && f.FollowingId == userId1, cancellationToken);

            if (!user1FollowsUser2 || !user2FollowsUser1)
            {
                throw new UnauthorizedAccessException("You can only message users you follow and who follow you back. Please follow each other first.");
            }

            privateChat = new PrivateChat
            {
                User1Id = userId1,
                User2Id = userId2,
                CreatedAt = DateTime.UtcNow
            };

            _context.PrivateChats.Add(privateChat);
            await _context.SaveChangesAsync(cancellationToken);

            // Reload with includes
            privateChat = await _context.PrivateChats
                .Include(pc => pc.User1)
                .Include(pc => pc.User2)
                .FirstOrDefaultAsync(pc => pc.PrivateChatID == privateChat.PrivateChatID, cancellationToken);
        }
        
        if (privateChat == null)
        {
            throw new InvalidOperationException("Private chat could not be loaded.");
        }

        // Determine current user (request.User1Id is the current user)
        var currentUserId = request.User1Id;
        
        // Get unread count for the requesting user
        var unreadCount = await _context.ChatMessages
            .CountAsync(m => m.PrivateChatId == privateChat.PrivateChatID && 
                           !m.IsRead && 
                           m.SenderId != currentUserId &&
                           !m.IsDeleted, cancellationToken);

        // Get last message
        var lastMessage = await _context.ChatMessages
            .Include(m => m.Sender)
            .Where(m => m.PrivateChatId == privateChat.PrivateChatID && !m.IsDeleted)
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
        var otherUser = privateChat.User1Id == currentUserId 
            ? (privateChat.User2 ?? throw new InvalidOperationException("User2 not found"))
            : (privateChat.User1 ?? throw new InvalidOperationException("User1 not found"));

        return new PrivateChatDto
        {
            PrivateChatID = privateChat.PrivateChatID,
            User1Id = privateChat.User1Id,
            User1Name = privateChat.User1.UserName ?? privateChat.User1.Email ?? string.Empty,
            User1ImageUrl = privateChat.User1.ProfileImageUrl,
            User2Id = privateChat.User2Id,
            User2Name = privateChat.User2.UserName ?? privateChat.User2.Email ?? string.Empty,
            User2ImageUrl = privateChat.User2.ProfileImageUrl,
            CreatedAt = privateChat.CreatedAt,
            UnreadCount = unreadCount,
            LastMessage = lastMessage,
            OtherUser = new PrivateChatUserDto
            {
                UserId = otherUser.Id,
                UserName = otherUser.UserName ?? otherUser.Email ?? string.Empty,
                ImageUrl = otherUser.ProfileImageUrl
            }
        };
    }
}

