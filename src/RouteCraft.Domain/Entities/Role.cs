using Microsoft.AspNetCore.Identity;

namespace RouteCraft.Domain.Entities;

public class Role : IdentityRole
{
    // Inherits:
    // - Id: string (PK)
    // - Name: string (UQ)
    // - NormalizedName: string
    // - ConcurrencyStamp: string
}

