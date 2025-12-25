using MediatR;
using Microsoft.EntityFrameworkCore;
using RouteCraft.Application.Common.Interfaces;
using RouteCraft.Application.DTOs.Chat;
using RouteCraft.Application.Features.Notifications.Commands;
using RouteCraft.Domain.Entities;
using RouteCraft.Domain.Enums;

namespace RouteCraft.Application.Features.Chat.Commands;

public class SendMessageCommandHandler : IRequestHandler<SendMessageCommand, ChatMessageDto>
{
    private readonly IApplicationDbContext _context;
    private readonly IMediator _mediator;

    public SendMessageCommandHandler(IApplicationDbContext context, IMediator mediator)
    {
        _context = context;
        _mediator = mediator;
    }

    public async Task<ChatMessageDto> Handle(SendMessageCommand request, CancellationToken cancellationToken)
    {
        // Validate that either GroupChatId or PrivateChatId is provided, but not both
        if (request.GroupChatId.HasValue == request.PrivateChatId.HasValue)
        {
            throw new ArgumentException("Either GroupChatId or PrivateChatId must be provided, but not both.");
        }

        var sender = await _context.Users
            .FirstOrDefaultAsync(u => u.Id == request.SenderId, cancellationToken);

        if (sender == null)
        {
            throw new ArgumentException("Sender not found.");
        }

        // Validate chat exists and user has access
        PrivateChat? privateChat = null;
        
        if (request.GroupChatId.HasValue)
        {
            var groupChat = await _context.GroupChats
                .Include(gc => gc.Participants)
                .Include(gc => gc.Group)
                .FirstOrDefaultAsync(gc => gc.GroupChatID == request.GroupChatId.Value && !gc.IsDeleted, cancellationToken);

            if (groupChat == null)
            {
                throw new ArgumentException("Group chat not found.");
            }

            var isParticipant = groupChat.Participants.Any(p => p.UserId == request.SenderId && !p.HasLeft);
            if (!isParticipant)
            {
                throw new UnauthorizedAccessException("You are not a participant of this group chat.");
            }

            // Check if this is an admin-only chat (Announcement channel)
            if (groupChat.IsAdminOnly)
            {
                // Only group creator (admin) can send messages
                if (groupChat.Group.CreatorId != request.SenderId)
                {
                    throw new UnauthorizedAccessException("Only the group admin can send messages in announcement channels.");
                }
            }
        }
        else if (request.PrivateChatId.HasValue)
        {
            privateChat = await _context.PrivateChats
                .FirstOrDefaultAsync(pc => pc.PrivateChatID == request.PrivateChatId.Value && !pc.IsDeleted, cancellationToken);

            if (privateChat == null)
            {
                throw new ArgumentException("Private chat not found.");
            }

            if (privateChat.User1Id != request.SenderId && privateChat.User2Id != request.SenderId)
            {
                throw new UnauthorizedAccessException("You are not a participant of this private chat.");
            }

            // Check if users are following each other (both directions)
            var recipientId = privateChat.User1Id == request.SenderId 
                ? privateChat.User2Id 
                : privateChat.User1Id;

            var senderFollowsRecipient = await _context.UserFollows
                .AnyAsync(f => f.FollowerId == request.SenderId && f.FollowingId == recipientId, cancellationToken);

            var recipientFollowsSender = await _context.UserFollows
                .AnyAsync(f => f.FollowerId == recipientId && f.FollowingId == request.SenderId, cancellationToken);

            if (!senderFollowsRecipient || !recipientFollowsSender)
            {
                throw new UnauthorizedAccessException("You can only send messages to users you follow and who follow you back. Please follow each other first.");
            }
        }

        var message = new ChatMessage
        {
            SenderId = request.SenderId,
            Content = request.Content,
            GroupChatId = request.GroupChatId,
            PrivateChatId = request.PrivateChatId,
            SentAt = DateTime.UtcNow,
            IsRead = false
        };

        _context.ChatMessages.Add(message);
        await _context.SaveChangesAsync(cancellationToken);

        // Reload message with sender info
        message = await _context.ChatMessages
            .Include(m => m.Sender)
            .FirstOrDefaultAsync(m => m.ChatMessageID == message.ChatMessageID, cancellationToken);
        
        if (message == null)
        {
            throw new InvalidOperationException("Message was not saved correctly.");
        }

        // Create notification for private chat messages (not for sender)
        if (request.PrivateChatId.HasValue)
        {
            try
            {
                var recipientId = privateChat.User1Id == request.SenderId 
                    ? privateChat.User2Id 
                    : privateChat.User1Id;

                await _mediator.Send(new CreateNotificationCommand
                {
                    UserId = recipientId,
                    Type = NotificationType.Message,
                    Title = "New Message",
                    Message = $"{sender.UserName ?? sender.Email} sent you a message.",
                    RelatedEntityId = message.ChatMessageID.ToString()
                }, cancellationToken);
            }
            catch (Exception)
            {
                // Don't fail the message operation if notification creation fails
            }
        }

        return new ChatMessageDto
        {
            ChatMessageID = message.ChatMessageID,
            Content = message.Content,
            SenderId = message.SenderId,
            SenderName = sender.UserName ?? sender.Email ?? string.Empty,
            SenderImageUrl = sender.ProfileImageUrl,
            GroupChatId = message.GroupChatId,
            PrivateChatId = message.PrivateChatId,
            SentAt = message.SentAt,
            IsRead = message.IsRead
        };
    }
}

