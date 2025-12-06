using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using RouteCraft.Application.Common.Interfaces;
using RouteCraft.Application.DTOs;
using RouteCraft.Application.Features.Comments.Queries;

namespace RouteCraft.Application.Features.Comments.Queries;

public class GetGroupCommentsQueryHandler : IRequestHandler<GetGroupCommentsQuery, List<GroupCommentDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly ILogger<GetGroupCommentsQueryHandler> _logger;

    public GetGroupCommentsQueryHandler(
        IApplicationDbContext context,
        ILogger<GetGroupCommentsQueryHandler> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<List<GroupCommentDto>> Handle(
        GetGroupCommentsQuery request, 
        CancellationToken cancellationToken)
    {
        // Query filters are automatically applied (Approved comments only, not deleted)
        var comments = await _context.GroupComments
            .Include(c => c.Author)
            .Where(c => c.GroupID == request.GroupID)
            .OrderByDescending(c => c.Timestamp)
            .ToListAsync(cancellationToken);

        _logger.LogInformation("Retrieved {Count} comments for Group {GroupID}", 
            comments.Count, request.GroupID);

        return comments.Select(c => new GroupCommentDto
        {
            GroupCommentID = c.GroupCommentID,
            Text = c.Text,
            Timestamp = c.Timestamp,
            Status = c.Status,
            ToxicityScore = c.ToxicityScore,
            AuthorID = c.AuthorID,
            AuthorName = c.Author?.UserName,
            AuthorEmail = c.Author?.Email,
            GroupID = c.GroupID
        }).ToList();
    }
}

