using MediatR;
using RouteCraft.Application.DTOs.Chat;

namespace RouteCraft.Application.Features.Chat.Queries;

public class GetUserPrivateChatsQuery : IRequest<List<PrivateChatDto>>
{
    public string UserId { get; set; } = string.Empty;
}

