using MediatR;
using RouteCraft.Application.DTOs;

namespace RouteCraft.Application.Features.Comments.Commands;

public class CreateGroupCommentCommand : IRequest<GroupCommentDto>
{
    public string Text { get; set; } = string.Empty;
    public int GroupID { get; set; }
    public string UserId { get; set; } = string.Empty; // Current user ID from JWT
}

