using Microsoft.EntityFrameworkCore;
using RouteCraft.Domain.Entities;

namespace RouteCraft.Application.Common.Interfaces;

public interface IApplicationDbContext
{
    DbSet<Group> Groups { get; }
    DbSet<UserGroup> UserGroups { get; }
    DbSet<GroupComment> GroupComments { get; }
    DbSet<AppUser> Users { get; }
    DbSet<ActivityType> ActivityTypes { get; }
    
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}




