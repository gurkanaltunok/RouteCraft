using MediatR;
using Microsoft.EntityFrameworkCore;
using RouteCraft.Application.Common.Interfaces;
using RouteCraft.Application.DTOs.Follow;
using RouteCraft.Application.Features.Notifications.Commands;
using RouteCraft.Domain.Entities;
using RouteCraft.Domain.Enums;

namespace RouteCraft.Application.Features.Follow.Commands;

public class FollowUserCommandHandler : IRequestHandler<FollowUserCommand, UserFollowDto>
{
    private readonly IApplicationDbContext _context;
    private readonly IMediator _mediator;

    public FollowUserCommandHandler(IApplicationDbContext context, IMediator mediator)
    {
        _context = context;
        _mediator = mediator;
    }

    public async Task<UserFollowDto> Handle(FollowUserCommand request, CancellationToken cancellationToken)
    {
        // Prevent self-follow
        if (request.FollowerId == request.FollowingId)
        {
            throw new InvalidOperationException("You cannot follow yourself.");
        }

        // Check if users exist
        var follower = await _context.Users
            .FirstOrDefaultAsync(u => u.Id == request.FollowerId, cancellationToken);
        
        var following = await _context.Users
            .FirstOrDefaultAsync(u => u.Id == request.FollowingId, cancellationToken);

        if (follower == null || following == null)
        {
            throw new ArgumentException("User not found.");
        }

        // Check if already following
        var existingFollow = await _context.UserFollows
            .FirstOrDefaultAsync(f => f.FollowerId == request.FollowerId && f.FollowingId == request.FollowingId, cancellationToken);

        if (existingFollow != null)
        {
            throw new InvalidOperationException("You are already following this user.");
        }

        // Create follow relationship
        var follow = new UserFollow
        {
            FollowerId = request.FollowerId,
            FollowingId = request.FollowingId,
            FollowedAt = DateTime.UtcNow
        };

        _context.UserFollows.Add(follow);
        await _context.SaveChangesAsync(cancellationToken);

        // Create notification for the user being followed
        try
        {
            await _mediator.Send(new CreateNotificationCommand
            {
                UserId = request.FollowingId,
                Type = NotificationType.Follow,
                Title = "New Follower",
                Message = $"{follower.UserName ?? follower.Email} started following you.",
                RelatedEntityId = request.FollowerId
            }, cancellationToken);
        }
        catch (Exception)
        {
            // Don't fail the follow operation if notification creation fails
        }

        return new UserFollowDto
        {
            UserFollowID = follow.UserFollowID,
            FollowerId = follow.FollowerId,
            FollowerName = follower.UserName ?? follower.Email ?? string.Empty,
            FollowerImageUrl = follower.ProfileImageUrl,
            FollowingId = follow.FollowingId,
            FollowingName = following.UserName ?? following.Email ?? string.Empty,
            FollowingImageUrl = following.ProfileImageUrl,
            FollowedAt = follow.FollowedAt
        };
    }
}

