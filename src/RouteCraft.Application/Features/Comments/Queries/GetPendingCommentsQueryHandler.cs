using MediatR;
using Microsoft.EntityFrameworkCore;
using RouteCraft.Application.Common.Interfaces;
using RouteCraft.Application.DTOs;
using RouteCraft.Domain.Enums;

namespace RouteCraft.Application.Features.Comments.Queries;

public class GetPendingCommentsQueryHandler : IRequestHandler<GetPendingCommentsQuery, List<PendingCommentDto>>
{
    private readonly IApplicationDbContext _context;

    public GetPendingCommentsQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<PendingCommentDto>> Handle(GetPendingCommentsQuery request, CancellationToken cancellationToken)
    {
        var pendingComments = new List<PendingCommentDto>();

        // Get pending travel plan comments (ignore global query filter that only shows approved comments)
        var travelPlanComments = await _context.TravelPlanComments
            .IgnoreQueryFilters()
            .Include(c => c.Author)
            .Include(c => c.TravelPlan)
            .Where(c => c.Status == CommentStatus.Pending && !c.IsDeleted)
            .OrderByDescending(c => c.Timestamp)
            .ToListAsync(cancellationToken);

        foreach (var comment in travelPlanComments)
        {
            pendingComments.Add(new PendingCommentDto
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

        // Get pending group comments (ignore global query filter that only shows approved comments)
        var groupComments = await _context.GroupComments
            .IgnoreQueryFilters()
            .Include(c => c.Author)
            .Include(c => c.Group)
            .Where(c => c.Status == CommentStatus.Pending && !c.IsDeleted)
            .OrderByDescending(c => c.Timestamp)
            .ToListAsync(cancellationToken);

        foreach (var comment in groupComments)
        {
            pendingComments.Add(new PendingCommentDto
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

        return pendingComments.OrderByDescending(c => c.Timestamp).ToList();
    }
}

