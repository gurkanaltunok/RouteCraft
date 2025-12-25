using MediatR;

namespace RouteCraft.Application.Features.Chat.Commands;

public class MarkMessagesAsReadCommand : IRequest<int>
{
    public string UserId { get; set; } = string.Empty;
    public int? PrivateChatId { get; set; }
    public int? GroupChatId { get; set; }
}
