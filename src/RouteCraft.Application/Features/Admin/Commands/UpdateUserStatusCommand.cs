using MediatR;

namespace RouteCraft.Application.Features.Admin.Commands;

public class UpdateUserStatusCommand : IRequest<bool>
{
    public string UserId { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}

