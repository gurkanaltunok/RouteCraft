using MediatR;

namespace RouteCraft.Application.Features.Chat.Queries;

public class GetPrivateChatIdByMessageIdQuery : IRequest<int?>
{
    public int MessageId { get; set; }
    public string UserId { get; set; } = string.Empty;
}
