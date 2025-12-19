using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using RouteCraft.Application.Common.Interfaces;
using RouteCraft.Domain.Entities;

namespace RouteCraft.Application.Features.Admin.Commands;

public class UpdateUserStatusCommandHandler : IRequestHandler<UpdateUserStatusCommand, bool>
{
    private readonly IApplicationDbContext _context;
    private readonly UserManager<AppUser> _userManager;

    public UpdateUserStatusCommandHandler(
        IApplicationDbContext context,
        UserManager<AppUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<bool> Handle(UpdateUserStatusCommand request, CancellationToken cancellationToken)
    {
        var user = await _userManager.FindByIdAsync(request.UserId);
        if (user == null)
        {
            return false;
        }

        user.IsActive = request.IsActive;
        var result = await _userManager.UpdateAsync(user);
        return result.Succeeded;
    }
}

