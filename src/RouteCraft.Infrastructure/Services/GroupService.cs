using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using RouteCraft.Application.Common.Interfaces;
using RouteCraft.Application.Common.Interfaces.Services;
using RouteCraft.Application.DTOs;
using RouteCraft.Application.Features.Notifications.Commands;
using RouteCraft.Domain.Entities;
using RouteCraft.Domain.Enums;
using MediatR;

namespace RouteCraft.Infrastructure.Services;

public class GroupService : IGroupService
{
    private readonly IApplicationDbContext _context;
    private readonly ILogger<GroupService> _logger;
    private readonly IMediator _mediator;

    public GroupService(IApplicationDbContext context, ILogger<GroupService> logger, IMediator mediator)
    {
        _context = context;
        _logger = logger;
        _mediator = mediator;
    }

    public async Task<GroupDto> CreateGroupAsync(CreateGroupDto createGroupDto, string creatorUserId, CancellationToken cancellationToken = default)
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

            // Automatically add creator as first member (admin)
            var userGroup = new UserGroup
            {
                UserID = creatorUserId,
                GroupID = group.GroupID
            };
            _context.UserGroups.Add(userGroup);
            await _context.SaveChangesAsync(cancellationToken);

            // Get ActivityType name
            var activityType = await _context.ActivityTypes
                .FirstOrDefaultAsync(at => at.ActivityTypeID == group.ActivityTypeID, cancellationToken);

            _logger.LogInformation("Group created successfully: {GroupId} by user {UserId}", group.GroupID, creatorUserId);

            return new GroupDto
            {
                GroupID = group.GroupID,
                Name = group.Name,
                Description = group.Description,
                ActivityTypeID = group.ActivityTypeID,
                ActivityTypeName = activityType?.Name,
                MemberCount = 1 // Creator is automatically added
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
            .Include(g => g.ActivityType)
            .FirstOrDefaultAsync(g => g.GroupID == groupId && !g.IsDeleted, cancellationToken);

        if (group == null) return null;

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

    public async Task<IEnumerable<GroupDto>> GetAllGroupsAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var groups = await _context.Groups
                .Include(g => g.ActivityType)
                .Where(g => !g.IsDeleted)
                .ToListAsync(cancellationToken);

            var groupDtos = new List<GroupDto>();
            
            foreach (var group in groups)
            {
                var memberCount = await _context.UserGroups
                    .CountAsync(ug => ug.GroupID == group.GroupID, cancellationToken);

                groupDtos.Add(new GroupDto
                {
                    GroupID = group.GroupID,
                    Name = group.Name,
                    Description = group.Description,
                    ActivityTypeID = group.ActivityTypeID,
                    ActivityTypeName = group.ActivityType?.Name,
                    MemberCount = memberCount
                });
            }

            return groupDtos;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in GetAllGroupsAsync: {Message}", ex.Message);
            throw;
        }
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
                UserName = ug.User.UserName,
                UserEmail = ug.User.Email,
                GroupID = ug.GroupID,
                GroupName = ug.Group.Name
            })
            .ToListAsync(cancellationToken);

        return members;
    }

    public async Task<bool> InviteUserToGroupAsync(string inviterUserId, string inviteeUserId, int groupId, CancellationToken cancellationToken = default)
    {
        try
        {
            // Check if user is already a member
            var isMember = await _context.UserGroups
                .AnyAsync(ug => ug.UserID == inviteeUserId && ug.GroupID == groupId, cancellationToken);

            if (isMember)
            {
                _logger.LogWarning("User {UserId} is already a member of group {GroupId}", inviteeUserId, groupId);
                return false;
            }

            // Check if inviter is a member (and preferably admin)
            var inviterIsMember = await _context.UserGroups
                .AnyAsync(ug => ug.UserID == inviterUserId && ug.GroupID == groupId, cancellationToken);

            if (!inviterIsMember)
            {
                _logger.LogWarning("User {UserId} is not a member of group {GroupId}, cannot invite", inviterUserId, groupId);
                return false;
            }

            // Get group and inviter info
            var group = await _context.Groups.FindAsync(new object[] { groupId }, cancellationToken);
            var inviter = await _context.Users.FindAsync(new object[] { inviterUserId }, cancellationToken);

            if (group == null || inviter == null)
            {
                return false;
            }

            // Check if notification already exists
            var existingNotification = await _context.Notifications
                .FirstOrDefaultAsync(n => n.UserId == inviteeUserId 
                    && n.Type == NotificationType.GroupInvitation
                    && n.RelatedEntityId == $"{groupId}"
                    && !n.IsRead
                    && !n.IsDeleted, cancellationToken);

            if (existingNotification != null)
            {
                _logger.LogInformation("Invitation already exists for user {UserId} to group {GroupId}", inviteeUserId, groupId);
                return true; // Already invited
            }

            // Create notification
            await _mediator.Send(new CreateNotificationCommand
            {
                UserId = inviteeUserId,
                Type = NotificationType.GroupInvitation,
                Title = "Group Invitation",
                Message = $"{inviter.UserName ?? inviter.Email} invited you to join the group \"{group.Name}\"",
                RelatedEntityId = groupId.ToString()
            }, cancellationToken);

            _logger.LogInformation("Group invitation sent: User {InviterId} invited {InviteeId} to group {GroupId}", 
                inviterUserId, inviteeUserId, groupId);

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error inviting user to group");
            throw;
        }
    }

    public async Task<bool> AcceptGroupInvitationAsync(string userId, int notificationId, CancellationToken cancellationToken = default)
    {
        try
        {
            // Get notification
            var notification = await _context.Notifications
                .FirstOrDefaultAsync(n => n.NotificationID == notificationId 
                    && n.UserId == userId 
                    && n.Type == NotificationType.GroupInvitation
                    && !n.IsDeleted, cancellationToken);

            if (notification == null)
            {
                _logger.LogWarning("Notification {NotificationId} not found or invalid", notificationId);
                return false;
            }

            // Parse group ID from RelatedEntityId
            if (!int.TryParse(notification.RelatedEntityId, out int groupId))
            {
                _logger.LogWarning("Invalid group ID in notification {NotificationId}", notificationId);
                return false;
            }

            // Check if user is already a member
            var isMember = await _context.UserGroups
                .AnyAsync(ug => ug.UserID == userId && ug.GroupID == groupId, cancellationToken);

            if (isMember)
            {
                // Mark notification as read and return
                notification.IsRead = true;
                await _context.SaveChangesAsync(cancellationToken);
                return true;
            }

            // Add user to group
            var userGroup = new UserGroup
            {
                UserID = userId,
                GroupID = groupId
            };

            _context.UserGroups.Add(userGroup);

            // Mark notification as read
            notification.IsRead = true;

            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("User {UserId} accepted invitation and joined group {GroupId}", userId, groupId);

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error accepting group invitation");
            throw;
        }
    }
}