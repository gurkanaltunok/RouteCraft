using MediatR;
using Microsoft.EntityFrameworkCore;
using RouteCraft.Application.Common.Interfaces;

namespace RouteCraft.Application.Features.Chat.Queries;

public class GetPrivateChatIdByMessageIdQueryHandler : IRequestHandler<GetPrivateChatIdByMessageIdQuery, int?>
{
    private readonly IApplicationDbContext _context;

    public GetPrivateChatIdByMessageIdQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<int?> Handle(GetPrivateChatIdByMessageIdQuery request, CancellationToken cancellationToken)
    {
        var message = await _context.ChatMessages
            .Include(m => m.PrivateChat)
            .FirstOrDefaultAsync(m => m.ChatMessageID == request.MessageId && !m.IsDeleted, cancellationToken);

        if (message == null || !message.PrivateChatId.HasValue)
        {
            return null;
        }

        // Verify user is a participant of the private chat
        var privateChat = await _context.PrivateChats
            .FirstOrDefaultAsync(pc => pc.PrivateChatID == message.PrivateChatId.Value && !pc.IsDeleted, cancellationToken);

        if (privateChat == null)
        {
            return null;
        }

        if (privateChat.User1Id != request.UserId && privateChat.User2Id != request.UserId)
        {
            // User is not a participant
            return null;
        }

        return message.PrivateChatId.Value;
    }
}
