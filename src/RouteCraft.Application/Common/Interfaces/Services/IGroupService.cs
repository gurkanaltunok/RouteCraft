using RouteCraft.Application.DTOs;

namespace RouteCraft.Application.Common.Interfaces.Services;

public interface IGroupService
{
    Task<GroupDto> CreateGroupAsync(CreateGroupDto createGroupDto, string creatorUserId, CancellationToken cancellationToken = default);
    Task<GroupDto?> GetGroupByIdAsync(int groupId, string? currentUserId = null, CancellationToken cancellationToken = default);
    Task<IEnumerable<GroupDto>> GetAllGroupsAsync(string? currentUserId = null, CancellationToken cancellationToken = default);
    Task<bool> JoinGroupAsync(string userId, int groupId, CancellationToken cancellationToken = default);
    Task<bool> LeaveGroupAsync(string userId, int groupId, CancellationToken cancellationToken = default);
    Task<IEnumerable<UserGroupDto>> GetGroupMembersAsync(int groupId, CancellationToken cancellationToken = default);
    Task<bool> InviteUserToGroupAsync(string inviterUserId, string inviteeUserId, int groupId, CancellationToken cancellationToken = default);
    Task<bool> AcceptGroupInvitationAsync(string userId, int notificationId, CancellationToken cancellationToken = default);
    Task<bool> RejectGroupInvitationAsync(string userId, int notificationId, CancellationToken cancellationToken = default);
    Task<bool> RemoveMemberFromGroupAsync(string adminUserId, string memberUserId, int groupId, CancellationToken cancellationToken = default);
    Task<bool> DeleteGroupAsync(string userId, int groupId, bool isAdmin = false, CancellationToken cancellationToken = default);
}




