using MediatR;
using RouteCraft.Application.DTOs.Chat;

namespace RouteCraft.Application.Features.Chat.Commands;

public class SendMessageCommand : IRequest<ChatMessageDto>
{
    public string SenderId { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public int? GroupChatId { get; set; }
    public int? PrivateChatId { get; set; }
}

