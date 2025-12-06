using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using RouteCraft.Application.Common.Interfaces;
using RouteCraft.Application.Common.Interfaces.Services;
using RouteCraft.Application.DTOs;
using RouteCraft.Domain.Entities;

namespace RouteCraft.Infrastructure.Services;

public class GroupService : IGroupService
{
    private readonly IApplicationDbContext _context;
    private readonly ILogger<GroupService> _logger;

    public GroupService(IApplicationDbContext context, ILogger<GroupService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<GroupDto> CreateGroupAsync(CreateGroupDto createGroupDto, CancellationToken cancellationToken = default)
    {
        try
        {
            var existingGroup = await _context.Groups
                .FirstOrDefaultAsync(g => g.Name == createGroupDto.Name, cancellationToken);

            if (existingGroup != null)
            {
                throw new InvalidOperationException($"A group with the name '{createGroupDto.Name}' already exists.");
            }

            var group = new Group
            {
                Name = createGroupDto.Name,
                Description = createGroupDto.Description,
                ActivityTypeID = createGroupDto.ActivityTypeID,
                IsDeleted = false
            };

            _context.Groups.Add(group);
            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Group created successfully: {GroupId}", group.GroupID);

            return new GroupDto
            {
                GroupID = group.GroupID,      // DÜZELTİLDİ
                Name = group.Name,
                Description = group.Description,
                ActivityTypeID = group.ActivityTypeID // DÜZELTİLDİ
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating group");
            throw;
        }
    }

    public async Task<GroupDto?> GetGroupByIdAsync(int groupId, CancellationToken cancellationToken = default)
    {
        var group = await _context.Groups
            .FirstOrDefaultAsync(g => g.GroupID == groupId, cancellationToken);

        if (group == null) return null;

        return new GroupDto
        {
            GroupID = group.GroupID,      // DÜZELTİLDİ
            Name = group.Name,
            Description = group.Description,
            ActivityTypeID = group.ActivityTypeID // DÜZELTİLDİ
        };
    }

    public async Task<IEnumerable<GroupDto>> GetAllGroupsAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Groups
            .Select(g => new GroupDto
            {
                GroupID = g.GroupID,          // DÜZELTİLDİ
                Name = g.Name,
                Description = g.Description,
                ActivityTypeID = g.ActivityTypeID // DÜZELTİLDİ
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> JoinGroupAsync(string userId, int groupId, CancellationToken cancellationToken = default)
    {
        var exists = await _context.UserGroups
            .AnyAsync(ug => ug.UserID == userId && ug.GroupID == groupId, cancellationToken);

        if (exists) return false;

        var userGroup = new UserGroup
        {
            UserID = userId,
            GroupID = groupId
        };

        _context.UserGroups.Add(userGroup);
        await _context.SaveChangesAsync(cancellationToken);
        
        return true;
    }

    public async Task<bool> LeaveGroupAsync(string userId, int groupId, CancellationToken cancellationToken = default)
    {
        var userGroup = await _context.UserGroups
            .FirstOrDefaultAsync(ug => ug.UserID == userId && ug.GroupID == groupId, cancellationToken);

        if (userGroup == null) return false;

        _context.UserGroups.Remove(userGroup);
        await _context.SaveChangesAsync(cancellationToken);

        return true;
    }

    public async Task<IEnumerable<UserGroupDto>> GetGroupMembersAsync(int groupId, CancellationToken cancellationToken = default)
    {
        var members = await _context.UserGroups
            .Include(ug => ug.User)
            .Where(ug => ug.GroupID == groupId)
            .Select(ug => new UserGroupDto
            {
                UserID = ug.UserID,
                GroupID = ug.GroupID
            })
            .ToListAsync(cancellationToken);

        return members;
    }
}