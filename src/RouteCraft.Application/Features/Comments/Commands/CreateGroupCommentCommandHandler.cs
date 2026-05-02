using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using RouteCraft.Application.Common.Interfaces;
using RouteCraft.Application.Common.Interfaces.Services;
using RouteCraft.Application.DTOs;
using RouteCraft.Application.Features.Comments.Commands;
using RouteCraft.Domain.Entities;

namespace RouteCraft.Application.Features.Comments.Commands;

public class CreateGroupCommentCommandHandler : IRequestHandler<CreateGroupCommentCommand, GroupCommentDto>
{
    private readonly IApplicationDbContext _context;
    private readonly IToxicityService _toxicityService;
    private readonly ILogger<CreateGroupCommentCommandHandler> _logger;

    public CreateGroupCommentCommandHandler(
        IApplicationDbContext context,
        IToxicityService toxicityService,
        ILogger<CreateGroupCommentCommandHandler> logger)
    {
        _context = context;
        _toxicityService = toxicityService;
        _logger = logger;
    }

    public async Task<GroupCommentDto> Handle(
        CreateGroupCommentCommand request, 
        CancellationToken cancellationToken)
    {
        // Step 1: Validate Group exists
        var group = await _context.Groups
            .FirstOrDefaultAsync(g => g.GroupID == request.GroupID, cancellationToken);

        if (group == null)
        {
            throw new InvalidOperationException($"Group with ID {request.GroupID} does not exist.");
        }

        // Step 2: Validate User exists and email is verified
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Id == request.UserId, cancellationToken);

        if (user == null)
        {
            throw new InvalidOperationException($"User with ID {request.UserId} does not exist.");
        }

        if (!user.EmailConfirmed)
        {
            throw new UnauthorizedAccessException("Please verify your email address before commenting. You can verify your email from your profile page.");
        }

        // Step 3: Analyze toxicity using AI service
        _logger.LogInformation("Analyzing toxicity for comment from user {UserId} on Group {GroupId}", 
            request.UserId, request.GroupID);

        var toxicityResult = await _toxicityService.AnalyzeTextAsync(request.Text, cancellationToken);

        // Determine comment status
        Domain.Enums.CommentStatus commentStatus;
        float? toxicityScore = null;
        
        if (toxicityResult.IsSuccess)
        {
            toxicityScore = toxicityResult.ToxicityScore;
            commentStatus = toxicityResult.RecommendedStatus;
            _logger.LogInformation("Toxicity analysis successful: Score={Score}, Status={Status}", 
                toxicityScore, commentStatus);
        }
        else
        {
            // If toxicity analysis fails, default to Approved for normal comments
            // This prevents blocking legitimate comments due to API issues
            _logger.LogWarning("Toxicity analysis failed for comment: {Error}. Defaulting to Approved status.", 
                toxicityResult.ErrorMessage);
            commentStatus = Domain.Enums.CommentStatus.Approved;
        }

        // Step 4: Create comment with toxicity analysis results
        var comment = new GroupComment
        {
            Text = request.Text,
            AuthorID = request.UserId,
            GroupID = request.GroupID,
            ToxicityScore = toxicityScore,
            Status = commentStatus,
            Timestamp = DateTime.UtcNow,
            IsDeleted = false
        };

        _context.GroupComments.Add(comment);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation(
            "Group comment created successfully: CommentID={CommentID}, ToxicityScore={Score}, Status={Status}, Language={Language}",
            comment.GroupCommentID,
            comment.ToxicityScore,
            comment.Status,
            toxicityResult.DetectedLanguage);

        // Step 5: Return DTO
        return new GroupCommentDto
        {
            GroupCommentID = comment.GroupCommentID,
            Text = comment.Text,
            Timestamp = comment.Timestamp,
            Status = comment.Status,
            ToxicityScore = comment.ToxicityScore,
            AuthorID = comment.AuthorID,
            AuthorName = user.UserName,
            AuthorEmail = user.Email,
            GroupID = comment.GroupID
        };
    }
}

