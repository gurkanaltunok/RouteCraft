using MediatR;
using Microsoft.EntityFrameworkCore;
using RouteCraft.Application.Common.Interfaces;

namespace RouteCraft.Application.Features.Chat.Commands;

public class MarkMessagesAsReadCommandHandler : IRequestHandler<MarkMessagesAsReadCommand, int>
{
    private readonly IApplicationDbContext _context;

    public MarkMessagesAsReadCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<int> Handle(MarkMessagesAsReadCommand request, CancellationToken cancellationToken)
    {
        var query = _context.ChatMessages
            .Where(m => !m.IsRead && !m.IsDeleted && m.SenderId != request.UserId);

        if (request.PrivateChatId.HasValue)
        {
            // Verify user is part of this private chat
            var privateChat = await _context.PrivateChats
                .FirstOrDefaultAsync(pc => pc.PrivateChatID == request.PrivateChatId &&
                    (pc.User1Id == request.UserId || pc.User2Id == request.UserId), cancellationToken);

            if (privateChat == null)
            {
                throw new UnauthorizedAccessException("You are not a participant of this chat.");
            }

            query = query.Where(m => m.PrivateChatId == request.PrivateChatId);
        }
        else if (request.GroupChatId.HasValue)
        {
            // Verify user is part of this group chat
            var isParticipant = await _context.GroupChatParticipants
                .AnyAsync(gcp => gcp.GroupChatID == request.GroupChatId && 
                    gcp.UserId == request.UserId && 
                    !gcp.HasLeft, cancellationToken);

            if (!isParticipant)
            {
                throw new UnauthorizedAccessException("You are not a participant of this chat.");
            }

            query = query.Where(m => m.GroupChatId == request.GroupChatId);
        }
        else
        {
            throw new ArgumentException("Either PrivateChatId or GroupChatId must be provided.");
        }

        var unreadMessages = await query.ToListAsync(cancellationToken);
        
        foreach (var message in unreadMessages)
        {
            message.IsRead = true;
        }

        await _context.SaveChangesAsync(cancellationToken);
        
        return unreadMessages.Count;
    }
}
