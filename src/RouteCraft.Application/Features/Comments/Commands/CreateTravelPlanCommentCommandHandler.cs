using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using RouteCraft.Application.Common.Interfaces;
using RouteCraft.Application.Common.Interfaces.Services;
using RouteCraft.Application.DTOs;
using RouteCraft.Application.Features.Comments.Commands;
using RouteCraft.Domain.Entities;

namespace RouteCraft.Application.Features.Comments.Commands;

public class CreateTravelPlanCommentCommandHandler : IRequestHandler<CreateTravelPlanCommentCommand, TravelPlanCommentDto>
{
    private readonly IApplicationDbContext _context;
    private readonly IToxicityService _toxicityService;
    private readonly ILogger<CreateTravelPlanCommentCommandHandler> _logger;

    public CreateTravelPlanCommentCommandHandler(
        IApplicationDbContext context,
        IToxicityService toxicityService,
        ILogger<CreateTravelPlanCommentCommandHandler> logger)
    {
        _context = context;
        _toxicityService = toxicityService;
        _logger = logger;
    }

    public async Task<TravelPlanCommentDto> Handle(
        CreateTravelPlanCommentCommand request, 
        CancellationToken cancellationToken)
    {
        // Step 1: Validate TravelPlan exists
        var travelPlan = await _context.TravelPlans
            .FirstOrDefaultAsync(tp => tp.TravelPlanID == request.TravelPlanID, cancellationToken);

        if (travelPlan == null)
        {
            throw new InvalidOperationException($"TravelPlan with ID {request.TravelPlanID} does not exist.");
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
        _logger.LogInformation("Analyzing toxicity for comment from user {UserId} on TravelPlan {TravelPlanId}", 
            request.UserId, request.TravelPlanID);

        var toxicityResult = await _toxicityService.AnalyzeTextAsync(request.Text, cancellationToken);

        // Determine comment status
        Domain.Enums.CommentStatus commentStatus;
        float? toxicityScore = null;
        
        if (toxicityResult.IsSuccess)
        {
            toxicityScore = toxicityResult.ToxicityScore;
            commentStatus = toxicityResult.RecommendedStatus;
            _logger.LogInformation("✅ Toxicity analysis successful: Score={Score}, Status={Status}, Language={Language}, Translated={Translated}", 
                toxicityScore, commentStatus, toxicityResult.DetectedLanguage, toxicityResult.WasTranslated);
        }
        else
        {
            // If toxicity analysis fails, default to Approved for normal comments
            // This prevents blocking legitimate comments due to API issues
            _logger.LogWarning("❌ Toxicity analysis FAILED for comment. Error: {Error}. Defaulting to Approved status with null toxicity score.", 
                toxicityResult.ErrorMessage ?? "Unknown error");
            commentStatus = Domain.Enums.CommentStatus.Approved;
            // toxicityScore remains null to indicate analysis was not performed
        }

        // Step 4: Create comment with toxicity analysis results
        var comment = new TravelPlanComment
        {
            Text = request.Text,
            AuthorID = request.UserId,
            TravelPlanID = request.TravelPlanID,
            ToxicityScore = toxicityScore,
            Status = commentStatus,
            Timestamp = DateTime.UtcNow,
            IsDeleted = false
        };

        _context.TravelPlanComments.Add(comment);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation(
            "Comment created successfully: CommentID={CommentID}, ToxicityScore={Score}, Status={Status}, Language={Language}",
            comment.CommentID,
            comment.ToxicityScore,
            comment.Status,
            toxicityResult.DetectedLanguage);

        // Step 5: Return DTO
        return new TravelPlanCommentDto
        {
            CommentID = comment.CommentID,
            Text = comment.Text,
            Timestamp = comment.Timestamp,
            Status = comment.Status,
            ToxicityScore = comment.ToxicityScore,
            AuthorID = comment.AuthorID,
            AuthorName = user.UserName,
            AuthorEmail = user.Email,
            AuthorImageUrl = user.ProfileImageUrl,
            TravelPlanID = comment.TravelPlanID
        };
    }
}

