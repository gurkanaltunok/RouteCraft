using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using RouteCraft.Application.Common.Interfaces;
using RouteCraft.Application.Common.Interfaces.Services;
using RouteCraft.Application.DTOs;
using RouteCraft.Domain.Entities;
using RouteCraft.Domain.Enums;

namespace RouteCraft.Infrastructure.Services;

public class GroupCommentService : IGroupCommentService
{
    private readonly IApplicationDbContext _context;
    private readonly ILogger<GroupCommentService> _logger;

    public GroupCommentService(IApplicationDbContext context, ILogger<GroupCommentService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<GroupCommentDto> AddCommentAsync(CreateGroupCommentDto createCommentDto, CancellationToken cancellationToken = default)
    {
        try
        {
            // Verify user exists
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Id == createCommentDto.AuthorID, cancellationToken);

            if (user == null)
            {
                throw new InvalidOperationException($"User with ID '{createCommentDto.AuthorID}' does not exist.");
            }

            // Verify group exists
            var group = await _context.Groups
                .FirstOrDefaultAsync(g => g.GroupID == createCommentDto.GroupID, cancellationToken);

            if (group == null)
            {
                throw new InvalidOperationException($"Group with ID {createCommentDto.GroupID} does not exist.");
            }

            var comment = new GroupComment
            {
                Text = createCommentDto.Text,
                Timestamp = DateTime.UtcNow, // Business Rule: Set timestamp to UtcNow
                Status = CommentStatus.Pending, // Default status
                AuthorID = createCommentDto.AuthorID,
                GroupID = createCommentDto.GroupID,
                IsDeleted = false
            };

            _context.GroupComments.Add(comment);
            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Group comment added successfully: {CommentId} by User {UserId} in Group {GroupId}", 
                comment.GroupCommentID, createCommentDto.AuthorID, createCommentDto.GroupID);

            return new GroupCommentDto
            {
                GroupCommentID = comment.GroupCommentID,
                Text = comment.Text,
                Timestamp = comment.Timestamp,
                Status = comment.Status,
                ToxicityScore = comment.ToxicityScore,
                AuthorID = comment.AuthorID,
                AuthorName = user.UserName,
                GroupID = comment.GroupID
            };
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Database error while adding group comment: GroupId={GroupId}, AuthorId={AuthorId}", 
                createCommentDto.GroupID, createCommentDto.AuthorID);
            throw new InvalidOperationException("An error occurred while adding the comment.", ex);
        }
    }

    public async Task<IEnumerable<GroupCommentDto>> GetCommentsByGroupIdAsync(int groupId, CancellationToken cancellationToken = default)
    {
        try
        {
            // Verify group exists
            var groupExists = await _context.Groups
                .AnyAsync(g => g.GroupID == groupId, cancellationToken);

            if (!groupExists)
            {
                throw new InvalidOperationException($"Group with ID {groupId} does not exist.");
            }

            var comments = await _context.GroupComments
                .Include(gc => gc.Author)
                .Where(gc => gc.GroupID == groupId)
                .OrderByDescending(gc => gc.Timestamp)
                .ToListAsync(cancellationToken);

            return comments.Select(comment => new GroupCommentDto
            {
                GroupCommentID = comment.GroupCommentID,
                Text = comment.Text,
                Timestamp = comment.Timestamp,
                Status = comment.Status,
                ToxicityScore = comment.ToxicityScore,
                AuthorID = comment.AuthorID,
                AuthorName = comment.Author?.UserName,
                GroupID = comment.GroupID
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving group comments: GroupId={GroupId}", groupId);
            throw new InvalidOperationException("An error occurred while retrieving group comments.", ex);
        }
    }
}

