using MediatR;
using Microsoft.EntityFrameworkCore;
using RouteCraft.Application.Common.Interfaces;
using RouteCraft.Application.DTOs.Chat;

namespace RouteCraft.Application.Features.Chat.Queries;

public class GetPrivateChatMessagesQueryHandler : IRequestHandler<GetPrivateChatMessagesQuery, List<ChatMessageDto>>
{
    private readonly IApplicationDbContext _context;

    public GetPrivateChatMessagesQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<ChatMessageDto>> Handle(GetPrivateChatMessagesQuery request, CancellationToken cancellationToken)
    {
        var privateChat = await _context.PrivateChats
            .FirstOrDefaultAsync(pc => pc.PrivateChatID == request.PrivateChatId && !pc.IsDeleted, cancellationToken);

        if (privateChat == null)
        {
            throw new ArgumentException("Private chat not found.");
        }

        if (privateChat.User1Id != request.UserId && privateChat.User2Id != request.UserId)
        {
            throw new UnauthorizedAccessException("You are not a participant of this private chat.");
        }

        // Mark messages as read BEFORE querying (so DTOs have correct IsRead values)
        var unreadMessages = await _context.ChatMessages
            .Where(m => m.PrivateChatId == request.PrivateChatId && 
                       !m.IsRead && 
                       m.SenderId != request.UserId &&
                       !m.IsDeleted)
            .ToListAsync(cancellationToken);

        foreach (var msg in unreadMessages)
        {
            msg.IsRead = true;
        }

        // Update last read time
        if (privateChat.User1Id == request.UserId)
        {
            privateChat.User1LastReadAt = DateTime.UtcNow;
        }
        else
        {
            privateChat.User2LastReadAt = DateTime.UtcNow;
        }

        await _context.SaveChangesAsync(cancellationToken);

        // Now query messages with updated IsRead values
        var query = _context.ChatMessages
            .Include(m => m.Sender)
            .Where(m => m.PrivateChatId == request.PrivateChatId && !m.IsDeleted)
            .OrderByDescending(m => m.SentAt);

        if (request.Skip.HasValue)
        {
            query = (IOrderedQueryable<Domain.Entities.ChatMessage>)query.Skip(request.Skip.Value);
        }

        if (request.Take.HasValue)
        {
            query = (IOrderedQueryable<Domain.Entities.ChatMessage>)query.Take(request.Take.Value);
        }

        var messages = await query
            .Select(m => new ChatMessageDto
            {
                ChatMessageID = m.ChatMessageID,
                Content = m.Content,
                SenderId = m.SenderId,
                SenderName = m.Sender.UserName ?? m.Sender.Email ?? string.Empty,
                SenderImageUrl = m.Sender.ProfileImageUrl,
                GroupChatId = m.GroupChatId,
                PrivateChatId = m.PrivateChatId,
                SentAt = m.SentAt,
                IsRead = m.IsRead
            })
            .ToListAsync(cancellationToken);

        return messages.OrderBy(m => m.SentAt).ToList();
    }
}

