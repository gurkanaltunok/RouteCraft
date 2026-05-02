using MediatR;
using RouteCraft.Application.DTOs.Follow;

namespace RouteCraft.Application.Features.Follow.Queries;

public class SearchUsersQuery : IRequest<List<UserProfileSummaryDto>>
{
    public string SearchTerm { get; set; } = string.Empty;
    public int Skip { get; set; } = 0;
    public int Take { get; set; } = 20;
    public string CurrentUserId { get; set; } = string.Empty;
}

