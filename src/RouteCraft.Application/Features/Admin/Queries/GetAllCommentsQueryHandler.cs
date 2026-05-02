using MediatR;
using Microsoft.EntityFrameworkCore;
using RouteCraft.Application.Common.Interfaces;
using RouteCraft.Application.DTOs;
using RouteCraft.Domain.Enums;

namespace RouteCraft.Application.Features.Admin.Queries;

public class GetAllCommentsQueryHandler : IRequestHandler<GetAllCommentsQuery, List<PendingCommentDto>>
{
    private readonly IApplicationDbContext _context;

    public GetAllCommentsQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<PendingCommentDto>> Handle(GetAllCommentsQuery request, CancellationToken cancellationToken)
    {
        var allComments = new List<PendingCommentDto>();

        // Get travel plan comments
        if (request.CommentType == null || request.CommentType == "TravelPlan")
        {
            var travelPlanQuery = _context.TravelPlanComments
                .IgnoreQueryFilters()
                .Include(c => c.Author)
                .Include(c => c.TravelPlan)
                .Where(c => !c.IsDeleted);

            if (request.Status.HasValue)
            {
                travelPlanQuery = travelPlanQuery.Where(c => c.Status == request.Status.Value);
            }

            var travelPlanComments = await travelPlanQuery
                .OrderByDescending(c => c.Timestamp)
                .ToListAsync(cancellationToken);

            foreach (var comment in travelPlanComments)
            {
                allComments.Add(new PendingCommentDto
                {
                    CommentID = comment.CommentID,
                    Text = comment.Text,
                    Timestamp = comment.Timestamp,
                    Status = comment.Status,
                    ToxicityScore = comment.ToxicityScore,
                    AuthorID = comment.AuthorID,
                    AuthorName = comment.Author.UserName,
                    AuthorEmail = comment.Author.Email,
                    CommentType = "TravelPlan",
                    RelatedEntityID = comment.TravelPlanID,
                    RelatedEntityTitle = comment.TravelPlan?.Title ?? "N/A (Deleted)"
                });
            }
        }

        // Get group comments
        if (request.CommentType == null || request.CommentType == "Group")
        {
            var groupQuery = _context.GroupComments
                .IgnoreQueryFilters()
                .Include(c => c.Author)
                .Include(c => c.Group)
                .Where(c => !c.IsDeleted);

            if (request.Status.HasValue)
            {
                groupQuery = groupQuery.Where(c => c.Status == request.Status.Value);
            }

            var groupComments = await groupQuery
                .OrderByDescending(c => c.Timestamp)
                .ToListAsync(cancellationToken);

            foreach (var comment in groupComments)
            {
                allComments.Add(new PendingCommentDto
                {
                    CommentID = comment.GroupCommentID,
                    Text = comment.Text,
                    Timestamp = comment.Timestamp,
                    Status = comment.Status,
                    ToxicityScore = comment.ToxicityScore,
                    AuthorID = comment.AuthorID,
                    AuthorName = comment.Author.UserName,
                    AuthorEmail = comment.Author.Email,
                    CommentType = "Group",
                    RelatedEntityID = comment.GroupID,
                    RelatedEntityTitle = comment.Group?.Name ?? "N/A (Deleted)"
                });
            }
        }

        return allComments.OrderByDescending(c => c.Timestamp).ToList();
    }
}

