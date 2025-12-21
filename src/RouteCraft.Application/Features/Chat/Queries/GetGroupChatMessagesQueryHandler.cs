using MediatR;
using Microsoft.EntityFrameworkCore;
using RouteCraft.Application.Common.Interfaces;
using RouteCraft.Application.DTOs.Chat;

namespace RouteCraft.Application.Features.Chat.Queries;

public class GetGroupChatMessagesQueryHandler : IRequestHandler<GetGroupChatMessagesQuery, List<ChatMessageDto>>
{
    private readonly IApplicationDbContext _context;

    public GetGroupChatMessagesQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<ChatMessageDto>> Handle(GetGroupChatMessagesQuery request, CancellationToken cancellationToken)
    {
        // Verify user is a participant
        var isParticipant = await _context.GroupChatParticipants
            .AnyAsync(p => p.GroupChatID == request.GroupChatId && p.UserId == request.UserId && !p.HasLeft, cancellationToken);

        if (!isParticipant)
        {
            throw new UnauthorizedAccessException("You are not a participant of this group chat.");
        }

        // Mark messages as read BEFORE querying (so DTOs have correct IsRead values)
        var unreadMessages = await _context.ChatMessages
            .Where(m => m.GroupChatId == request.GroupChatId && 
                       !m.IsRead && 
                       m.SenderId != request.UserId &&
                       !m.IsDeleted)
            .ToListAsync(cancellationToken);

        foreach (var msg in unreadMessages)
        {
            msg.IsRead = true;
        }

        // Update last read time
        var participant = await _context.GroupChatParticipants
            .FirstOrDefaultAsync(p => p.GroupChatID == request.GroupChatId && p.UserId == request.UserId, cancellationToken);

        if (participant != null)
        {
            participant.LastReadAt = DateTime.UtcNow;
        }

        await _context.SaveChangesAsync(cancellationToken);

        // Now query messages with updated IsRead values
        var query = _context.ChatMessages
            .Include(m => m.Sender)
            .Where(m => m.GroupChatId == request.GroupChatId && !m.IsDeleted)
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

