using MediatR;
using Microsoft.EntityFrameworkCore;
using RouteCraft.Application.Common.Interfaces;
using RouteCraft.Domain.Entities;

namespace RouteCraft.Application.Features.Follow.Commands;

public class UnfollowUserCommandHandler : IRequestHandler<UnfollowUserCommand, Unit>
{
    private readonly IApplicationDbContext _context;

    public UnfollowUserCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Unit> Handle(UnfollowUserCommand request, CancellationToken cancellationToken)
    {
        var follow = await _context.UserFollows
            .FirstOrDefaultAsync(f => f.FollowerId == request.FollowerId && f.FollowingId == request.FollowingId, cancellationToken);

        if (follow == null)
        {
            throw new InvalidOperationException("You are not following this user.");
        }

        _context.UserFollows.Remove(follow);
        await _context.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}

