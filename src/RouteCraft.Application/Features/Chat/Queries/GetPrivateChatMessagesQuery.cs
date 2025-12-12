using MediatR;
using RouteCraft.Application.DTOs.Chat;

namespace RouteCraft.Application.Features.Chat.Queries;

public class GetPrivateChatMessagesQuery : IRequest<List<ChatMessageDto>>
{
    public int PrivateChatId { get; set; }
    public string UserId { get; set; } = string.Empty;
    public int? Skip { get; set; }
    public int? Take { get; set; } = 50;
}

