using MediatR;
using Microsoft.EntityFrameworkCore;
using RouteCraft.Application.Common.Interfaces;
using RouteCraft.Application.DTOs;
using RouteCraft.Domain.Enums;

namespace RouteCraft.Application.Features.Comments.Commands;

public class UpdateCommentStatusCommandHandler : IRequestHandler<UpdateCommentStatusCommand, PendingCommentDto>
{
    private readonly IApplicationDbContext _context;

    public UpdateCommentStatusCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<PendingCommentDto> Handle(UpdateCommentStatusCommand request, CancellationToken cancellationToken)
    {
        if (request.CommentType == "TravelPlan")
        {
            var comment = await _context.TravelPlanComments
                .IgnoreQueryFilters()
                .Include(c => c.Author)
                .Include(c => c.TravelPlan)
                .FirstOrDefaultAsync(c => c.CommentID == request.CommentID && !c.IsDeleted, cancellationToken);

            if (comment == null)
            {
                throw new InvalidOperationException($"Travel plan comment with ID {request.CommentID} not found.");
            }

            // If rejecting, delete the comment permanently
            if (request.NewStatus == CommentStatus.Rejected)
            {
                _context.TravelPlanComments.Remove(comment);
            }
            else
            {
                comment.Status = request.NewStatus;
            }
            await _context.SaveChangesAsync(cancellationToken);

            return new PendingCommentDto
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
                RelatedEntityTitle = comment.TravelPlan.Title
            };
        }
        else if (request.CommentType == "Group")
        {
            var comment = await _context.GroupComments
                .IgnoreQueryFilters()
                .Include(c => c.Author)
                .Include(c => c.Group)
                .FirstOrDefaultAsync(c => c.GroupCommentID == request.CommentID && !c.IsDeleted, cancellationToken);

            if (comment == null)
            {
                throw new InvalidOperationException($"Group comment with ID {request.CommentID} not found.");
            }

            // If rejecting, delete the comment permanently
            if (request.NewStatus == CommentStatus.Rejected)
            {
                _context.GroupComments.Remove(comment);
            }
            else
            {
                comment.Status = request.NewStatus;
            }
            await _context.SaveChangesAsync(cancellationToken);

            return new PendingCommentDto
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
                RelatedEntityTitle = comment.Group.Name
            };
        }
        else
        {
            throw new InvalidOperationException($"Invalid comment type: {request.CommentType}");
        }
    }
}

