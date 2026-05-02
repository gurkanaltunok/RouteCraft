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
                IsPublic = createGroupDto.IsPublic,
                CreatorId = creatorUserId,
                IsDeleted = false
            };

            _context.Groups.Add(group);
            await _context.SaveChangesAsync(cancellationToken);

            // Automatically add creator as first member
            var userGroup = new UserGroup
            {
                UserID = creatorUserId,
                GroupID = group.GroupID
            };
            _context.UserGroups.Add(userGroup);
            await _context.SaveChangesAsync(cancellationToken);

            // Create two group chat channels automatically
            // 1. Announcement channel - Only admin can send messages
            var announcementChat = new GroupChat
            {
                GroupID = group.GroupID,
                Name = $"📢 {group.Name} - Announcements",
                Description = "Announcements from group admin. Only admin can post here.",
                ChatType = GroupChatType.Announcement,
                IsAdminOnly = true,
                CreatedAt = DateTime.UtcNow
            };
            _context.GroupChats.Add(announcementChat);
            
            // 2. Discussion channel - All members can send messages
            var discussionChat = new GroupChat
            {
                GroupID = group.GroupID,
                Name = $"💬 {group.Name} - Discussion",
                Description = "General discussion for all group members.",
                ChatType = GroupChatType.Discussion,
                IsAdminOnly = false,
                CreatedAt = DateTime.UtcNow
            };
            _context.GroupChats.Add(discussionChat);
            
            await _context.SaveChangesAsync(cancellationToken);

            // Add creator as participant to both chats
            var announcementParticipant = new GroupChatParticipant
            {
                GroupChatID = announcementChat.GroupChatID,
                UserId = creatorUserId,
                JoinedAt = DateTime.UtcNow
            };
            _context.GroupChatParticipants.Add(announcementParticipant);

            var discussionParticipant = new GroupChatParticipant
            {
                GroupChatID = discussionChat.GroupChatID,
                UserId = creatorUserId,
                JoinedAt = DateTime.UtcNow
            };
            _context.GroupChatParticipants.Add(discussionParticipant);
            
            await _context.SaveChangesAsync(cancellationToken);

            // Get creator info
            var creator = await _context.Users
                .FirstOrDefaultAsync(u => u.Id == creatorUserId, cancellationToken);

            _logger.LogInformation("Group created successfully: {GroupId} by user {UserId}, IsPublic: {IsPublic}. Created announcement and discussion chats.", 
                group.GroupID, creatorUserId, group.IsPublic);

            return new GroupDto
            {
                GroupID = group.GroupID,
                Name = group.Name,
                Description = group.Description,
                IsPublic = group.IsPublic,
                CreatorId = group.CreatorId,
                CreatorName = creator?.UserName ?? creator?.Email,
                MemberCount = 1 // Creator is automatically added
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating group");
            throw;
        }
    }

    public async Task<GroupDto?> GetGroupByIdAsync(int groupId, string? currentUserId = null, CancellationToken cancellationToken = default)
    {
        var group = await _context.Groups
            .Include(g => g.Creator)
            .FirstOrDefaultAsync(g => g.GroupID == groupId && !g.IsDeleted, cancellationToken);

        if (group == null) return null;

        // Check if user can view this group (public or user is a member/creator)
        if (!group.IsPublic && !string.IsNullOrEmpty(currentUserId))
        {
            var canView = group.CreatorId == currentUserId || 
                         await _context.UserGroups
                             .AnyAsync(ug => ug.GroupID == groupId && ug.UserID == currentUserId, cancellationToken);
            
            if (!canView)
            {
                _logger.LogWarning("User {UserId} attempted to view private group {GroupId} without permission", 
                    currentUserId, groupId);
                return null; // User cannot view this private group
            }
        }

        var memberCount = await _context.UserGroups
            .CountAsync(ug => ug.GroupID == groupId, cancellationToken);

        return new GroupDto
        {
            GroupID = group.GroupID,
            Name = group.Name,
            Description = group.Description,
            IsPublic = group.IsPublic,
            CreatorId = group.CreatorId,
            CreatorName = group.Creator?.UserName ?? group.Creator?.Email,
            MemberCount = memberCount
        };
    }

    public async Task<IEnumerable<GroupDto>> GetAllGroupsAsync(string? currentUserId = null, CancellationToken cancellationToken = default)
    {
        try
        {
            // Get user's group IDs if userId is provided
            var userGroupIds = new HashSet<int>();
            if (!string.IsNullOrEmpty(currentUserId))
            {
                var groupIds = await _context.UserGroups
                    .Where(ug => ug.UserID == currentUserId)
                    .Select(ug => ug.GroupID)
                    .ToListAsync(cancellationToken);
                userGroupIds = new HashSet<int>(groupIds);
            }

            // Get all public groups OR private groups where user is a member or creator
            var groupsQuery = _context.Groups
                .Include(g => g.Creator)
                .Where(g => !g.IsDeleted && 
                           (g.IsPublic || 
                            (string.IsNullOrEmpty(currentUserId) ? false : 
                             (g.CreatorId == currentUserId || userGroupIds.Contains(g.GroupID)))));

            var groups = await groupsQuery.ToListAsync(cancellationToken);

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
                    IsPublic = group.IsPublic,
                    CreatorId = group.CreatorId,
                    CreatorName = group.Creator?.UserName ?? group.Creator?.Email,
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
        
        // Automatically add user to all group chat channels
        var groupChats = await _context.GroupChats
            .Where(gc => gc.GroupID == groupId && !gc.IsDeleted)
            .ToListAsync(cancellationToken);

        foreach (var chat in groupChats)
        {
            var existingParticipant = await _context.GroupChatParticipants
                .AnyAsync(p => p.GroupChatID == chat.GroupChatID && p.UserId == userId, cancellationToken);
            
            if (!existingParticipant)
            {
                var participant = new GroupChatParticipant
                {
                    GroupChatID = chat.GroupChatID,
                    UserId = userId,
                    JoinedAt = DateTime.UtcNow
                };
                _context.GroupChatParticipants.Add(participant);
            }
        }
        
        await _context.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("User {UserId} joined group {GroupId} and added to {ChatCount} chat channels", 
            userId, groupId, groupChats.Count);
        
        return true;
    }

    public async Task<bool> LeaveGroupAsync(string userId, int groupId, CancellationToken cancellationToken = default)
    {
        var userGroup = await _context.UserGroups
            .FirstOrDefaultAsync(ug => ug.UserID == userId && ug.GroupID == groupId, cancellationToken);

        if (userGroup == null) return false;

        _context.UserGroups.Remove(userGroup);
        
        // Mark user as left in all group chat channels
        var participants = await _context.GroupChatParticipants
            .Include(p => p.GroupChat)
            .Where(p => p.GroupChat.GroupID == groupId && p.UserId == userId && !p.HasLeft)
            .ToListAsync(cancellationToken);

        foreach (var participant in participants)
        {
            participant.HasLeft = true;
        }
        
        await _context.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("User {UserId} left group {GroupId} and removed from {ChatCount} chat channels", 
            userId, groupId, participants.Count);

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
                ProfileImageUrl = ug.User.ProfileImageUrl,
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

            // Check if inviter is the creator or a member (only creator can invite for private groups)
            var group = await _context.Groups
                .FirstOrDefaultAsync(g => g.GroupID == groupId && !g.IsDeleted, cancellationToken);

            if (group == null)
            {
                _logger.LogWarning("Group {GroupId} not found", groupId);
                return false;
            }

            var inviterIsCreator = group.CreatorId == inviterUserId;
            var inviterIsMember = await _context.UserGroups
                .AnyAsync(ug => ug.UserID == inviterUserId && ug.GroupID == groupId, cancellationToken);

            // For private groups, only creator can invite
            if (!group.IsPublic && !inviterIsCreator)
            {
                _logger.LogWarning("User {UserId} is not the creator of private group {GroupId}, cannot invite", inviterUserId, groupId);
                return false;
            }

            // For public groups, any member can invite
            if (group.IsPublic && !inviterIsMember)
            {
                _logger.LogWarning("User {UserId} is not a member of group {GroupId}, cannot invite", inviterUserId, groupId);
                return false;
            }

            // Get inviter info
            var inviter = await _context.Users.FindAsync(new object[] { inviterUserId }, cancellationToken);

            if (inviter == null)
            {
                _logger.LogWarning("Inviter {UserId} not found", inviterUserId);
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
                // User is already a member, delete the notification
                notification.IsDeleted = true;
                notification.IsRead = true;
                await _context.SaveChangesAsync(cancellationToken);
                _logger.LogInformation("User {UserId} already a member of group {GroupId}, notification deleted", userId, groupId);
                return true;
            }

            // Add user to group
            var userGroup = new UserGroup
            {
                UserID = userId,
                GroupID = groupId
            };

            _context.UserGroups.Add(userGroup);

            // Delete notification after acceptance
            notification.IsDeleted = true;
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

    public async Task<bool> RejectGroupInvitationAsync(string userId, int notificationId, CancellationToken cancellationToken = default)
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

            // Delete notification when rejected
            notification.IsDeleted = true;
            notification.IsRead = true;

            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("User {UserId} rejected group invitation {NotificationId}", userId, notificationId);

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error rejecting group invitation");
            throw;
        }
    }

    public async Task<bool> RemoveMemberFromGroupAsync(string adminUserId, string memberUserId, int groupId, CancellationToken cancellationToken = default)
    {
        try
        {
            var group = await _context.Groups
                .FirstOrDefaultAsync(g => g.GroupID == groupId && !g.IsDeleted, cancellationToken);

            if (group == null)
            {
                _logger.LogWarning("Group {GroupId} not found", groupId);
                return false;
            }

            // Only creator can remove members
            if (group.CreatorId != adminUserId)
            {
                _logger.LogWarning("User {AdminUserId} is not the creator of group {GroupId}, cannot remove members", adminUserId, groupId);
                return false;
            }

            // Cannot remove the creator
            if (group.CreatorId == memberUserId)
            {
                _logger.LogWarning("Cannot remove the group creator");
                return false;
            }

            // Find and remove the member
            var userGroup = await _context.UserGroups
                .FirstOrDefaultAsync(ug => ug.UserID == memberUserId && ug.GroupID == groupId, cancellationToken);

            if (userGroup == null)
            {
                _logger.LogWarning("User {MemberUserId} is not a member of group {GroupId}", memberUserId, groupId);
                return false;
            }

            _context.UserGroups.Remove(userGroup);
            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("User {MemberUserId} removed from group {GroupId} by admin {AdminUserId}", memberUserId, groupId, adminUserId);

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error removing member from group");
            throw;
        }
    }

    public async Task<bool> DeleteGroupAsync(string userId, int groupId, bool isAdmin = false, CancellationToken cancellationToken = default)
    {
        try
        {
            var group = await _context.Groups
                .FirstOrDefaultAsync(g => g.GroupID == groupId && !g.IsDeleted, cancellationToken);

            if (group == null)
            {
                _logger.LogWarning("Group {GroupId} not found", groupId);
                return false;
            }

            // Only creator or admin can delete the group
            if (!isAdmin && group.CreatorId != userId)
            {
                _logger.LogWarning("User {UserId} is not the creator of group {GroupId} and is not admin, cannot delete", userId, groupId);
                return false;
            }

            // Soft delete
            group.IsDeleted = true;
            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Group {GroupId} deleted by user {UserId}", groupId, userId);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting group");
            throw;
        }
    }
}