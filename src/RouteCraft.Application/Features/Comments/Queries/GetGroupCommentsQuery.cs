using MediatR;
using RouteCraft.Application.DTOs;

namespace RouteCraft.Application.Features.Comments.Queries;

public class GetGroupCommentsQuery : IRequest<List<GroupCommentDto>>
{
    public int GroupID { get; set; }
}

