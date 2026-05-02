using RouteCraft.Application.DTOs;

namespace RouteCraft.Application.Common.Interfaces.Services;

public interface IGroupCommentService
{
    Task<GroupCommentDto> AddCommentAsync(CreateGroupCommentDto createCommentDto, CancellationToken cancellationToken = default);
    Task<IEnumerable<GroupCommentDto>> GetCommentsByGroupIdAsync(int groupId, CancellationToken cancellationToken = default);
}




