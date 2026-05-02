using MediatR;
using RouteCraft.Application.DTOs;

namespace RouteCraft.Application.Features.Admin.Queries;

public class GetAllUsersQuery : IRequest<List<UserManagementDto>>
{
    public bool? IsActive { get; set; }
}

