using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using RouteCraft.Application.Common.Interfaces;
using RouteCraft.Application.DTOs;
using RouteCraft.Application.Features.Comments.Queries;

namespace RouteCraft.Application.Features.Comments.Queries;

public class GetTravelPlanCommentsQueryHandler : IRequestHandler<GetTravelPlanCommentsQuery, List<TravelPlanCommentDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly ILogger<GetTravelPlanCommentsQueryHandler> _logger;

    public GetTravelPlanCommentsQueryHandler(
        IApplicationDbContext context,
        ILogger<GetTravelPlanCommentsQueryHandler> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<List<TravelPlanCommentDto>> Handle(
        GetTravelPlanCommentsQuery request, 
        CancellationToken cancellationToken)
    {
        // Query filters are automatically applied (Approved comments only, not deleted)
        var comments = await _context.TravelPlanComments
            .Include(c => c.Author)
            .Where(c => c.TravelPlanID == request.TravelPlanID)
            .OrderByDescending(c => c.Timestamp)
            .ToListAsync(cancellationToken);

        _logger.LogInformation("Retrieved {Count} comments for TravelPlan {TravelPlanID}", 
            comments.Count, request.TravelPlanID);

        return comments.Select(c => new TravelPlanCommentDto
        {
            CommentID = c.CommentID,
            Text = c.Text,
            Timestamp = c.Timestamp,
            Status = c.Status,
            ToxicityScore = c.ToxicityScore,
            AuthorID = c.AuthorID,
            AuthorName = c.Author?.UserName,
            AuthorEmail = c.Author?.Email,
            AuthorImageUrl = c.Author?.ProfileImageUrl,
            TravelPlanID = c.TravelPlanID
        }).ToList();
    }
}

