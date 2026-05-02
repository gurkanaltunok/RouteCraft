using MediatR;
using RouteCraft.Application.DTOs.Chat;

namespace RouteCraft.Application.Features.Chat.Queries;

public class GetUserGroupChatsQuery : IRequest<List<GroupChatDto>>
{
    public string UserId { get; set; } = string.Empty;
}

