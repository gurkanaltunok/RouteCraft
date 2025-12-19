using MediatR;
using RouteCraft.Application.DTOs;
using RouteCraft.Domain.Enums;

namespace RouteCraft.Application.Features.Admin.Queries;

public class GetAllCommentsQuery : IRequest<List<PendingCommentDto>>
{
    public CommentStatus? Status { get; set; }
    public string? CommentType { get; set; } // "TravelPlan", "Group", or null for all
}

