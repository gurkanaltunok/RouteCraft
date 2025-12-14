using MediatR;
using RouteCraft.Application.DTOs.Chat;

namespace RouteCraft.Application.Features.Chat.Queries;

public class GetOrCreatePrivateChatQuery : IRequest<PrivateChatDto>
{
    public string User1Id { get; set; } = string.Empty;
    public string User2Id { get; set; } = string.Empty;
}

