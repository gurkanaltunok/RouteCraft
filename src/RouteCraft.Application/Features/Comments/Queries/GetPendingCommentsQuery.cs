using MediatR;
using RouteCraft.Application.DTOs;

namespace RouteCraft.Application.Features.Comments.Queries;

public class GetPendingCommentsQuery : IRequest<List<PendingCommentDto>>
{
}

