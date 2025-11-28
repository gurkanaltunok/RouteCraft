/*
 * ÖZGÜR: GroupService temporarily commented out
 * Missing dependencies: IApplicationDbContext, IGroupService, GroupDto
 * Please add these to Application layer, then uncomment this file
 */

/*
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
            // Business Rule: Name must be unique
            var existingGroup = await _context.Groups
                .FirstOrDefaultAsync(g => g.Name == createGroupDto.Name, cancellationToken);

            if (existingGroup != null)
            {
                throw new InvalidOperationException($"A group with the name '{createGroupDto.Name}' already exists.");
            }

            // Verify ActivityType exists
            var activityType = await _context.ActivityTypes
                .FirstOrDefaultAsync(at => at.ActivityTypeID == createGroupDto.ActivityTypeID, cancellationToken);

            if (activityType == null)
            {
                throw new InvalidOperationException($"ActivityType with ID {createGroupDto.ActivityTypeID} does not exist.");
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

            _logger.LogInformation("Group created successfully: {GroupId} - {GroupName}", group.GroupID, group.Name);

            return new GroupDto
            {
                GroupID = group.GroupID,
                Name = group.Name,
                Description = group.Description,
                ActivityTypeID = group.ActivityTypeID,
                ActivityTypeName = activityType.Name,
                MemberCount = 0
            };
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Database error while creating group: {GroupName}", createGroupDto.Name);
            throw new InvalidOperationException("An error occurred while creating the group.", ex);
        }
    }

    public async Task<GroupDto?> GetGroupByIdAsync(int groupId, CancellationToken cancellationToken = default)
    {
        try
        {
            var group = await _context.Groups
                .Include(g => g.ActivityType)
                .FirstOrDefaultAsync(g => g.GroupID == groupId, cancellationToken);

            if (group == null)
            {
                return null;
            }

            var memberCount = await _context.UserGroups
                .CountAsync(ug => ug.GroupID == groupId, cancellationToken);

            return new GroupDto
            {
                GroupID = group.GroupID,
                Name = group.Name,
                Description = group.Description,
                ActivityTypeID = group.ActivityTypeID,
                ActivityTypeName = group.ActivityType?.Name,
                MemberCount = memberCount
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving group: {GroupId}", groupId);
            throw new InvalidOperationException("An error occurred while retrieving the group.", ex);
        }
    }

    public async Task<IEnumerable<GroupDto>> GetAllGroupsAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var groups = await _context.Groups
                .Include(g => g.ActivityType)
                .ToListAsync(cancellationToken);

            var groupIds = groups.Select(g => g.GroupID).ToList();

            var memberCounts = await _context.UserGroups
                .Where(ug => groupIds.Contains(ug.GroupID))
                .GroupBy(ug => ug.GroupID)
                .Select(g => new { GroupID = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.GroupID, x => x.Count, cancellationToken);

            return groups.Select(group => new GroupDto
            {
                GroupID = group.GroupID,
                Name = group.Name,
                Description = group.Description,
                ActivityTypeID = group.ActivityTypeID,
                ActivityTypeName = group.ActivityType?.Name,
                MemberCount = memberCounts.GetValueOrDefault(group.GroupID, 0)
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving all groups");
            throw new InvalidOperationException("An error occurred while retrieving groups.", ex);
        }
    }

    public async Task<bool> JoinGroupAsync(string userId, int groupId, CancellationToken cancellationToken = default)
    {
        try
        {
            // Business Rule: Ensure the user isn't already a member
            var existingMembership = await _context.UserGroups
                .FirstOrDefaultAsync(ug => ug.UserID == userId && ug.GroupID == groupId, cancellationToken);

            if (existingMembership != null)
            {
                throw new InvalidOperationException("User is already a member of this group.");
            }

            // Verify user exists
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);

            if (user == null)
            {
                throw new InvalidOperationException($"User with ID '{userId}' does not exist.");
            }

            // Verify group exists
            var group = await _context.Groups
                .FirstOrDefaultAsync(g => g.GroupID == groupId, cancellationToken);

            if (group == null)
            {
                throw new InvalidOperationException($"Group with ID {groupId} does not exist.");
            }

            var userGroup = new UserGroup
            {
                UserID = userId,
                GroupID = groupId
            };

            _context.UserGroups.Add(userGroup);
            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("User {UserId} joined group {GroupId}", userId, groupId);

            return true;
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Database error while joining group: UserId={UserId}, GroupId={GroupId}", userId, groupId);
            throw new InvalidOperationException("An error occurred while joining the group.", ex);
        }
    }

    public async Task<bool> LeaveGroupAsync(string userId, int groupId, CancellationToken cancellationToken = default)
    {
        try
        {
            var userGroup = await _context.UserGroups
                .FirstOrDefaultAsync(ug => ug.UserID == userId && ug.GroupID == groupId, cancellationToken);

            if (userGroup == null)
            {
                return false; // User is not a member, so nothing to do
            }

            _context.UserGroups.Remove(userGroup);
            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("User {UserId} left group {GroupId}", userId, groupId);

            return true;
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Database error while leaving group: UserId={UserId}, GroupId={GroupId}", userId, groupId);
            throw new InvalidOperationException("An error occurred while leaving the group.", ex);
        }
    }

    public async Task<IEnumerable<UserGroupDto>> GetGroupMembersAsync(int groupId, CancellationToken cancellationToken = default)
    {
        try
        {
            var userGroups = await _context.UserGroups
                .Include(ug => ug.User)
                .Include(ug => ug.Group)
                .Where(ug => ug.GroupID == groupId)
                .ToListAsync(cancellationToken);

            return userGroups.Select(ug => new UserGroupDto
            {
                UserID = ug.UserID,
                UserName = ug.User?.UserName,
                UserEmail = ug.User?.Email,
                GroupID = ug.GroupID,
                GroupName = ug.Group?.Name
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving group members: GroupId={GroupId}", groupId);
            throw new InvalidOperationException("An error occurred while retrieving group members.", ex);
        }
    }
}
*/





