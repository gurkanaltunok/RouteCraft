using MediatR;
using RouteCraft.Application.DTOs;
using RouteCraft.Domain.Enums;

namespace RouteCraft.Application.Features.Comments.Commands;

public class UpdateCommentStatusCommand : IRequest<PendingCommentDto>
{
    public int CommentID { get; set; }
    public string CommentType { get; set; } = string.Empty; // "TravelPlan" or "Group"
    public CommentStatus NewStatus { get; set; }
}

