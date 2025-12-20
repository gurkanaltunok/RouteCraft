using Microsoft.AspNetCore.Identity;

namespace RouteCraft.Domain.Entities;

public class Role : IdentityRole
{
    // Inherits:
    // - Id: string (PK)
    // - Name: string (UQ)
    // - NormalizedName: string
    // - ConcurrencyStamp: string
    
    /// <summary>
    /// Numeric role identifier: 1 = User, 2 = Admin
    /// </summary>
    public int RoleID { get; set; }
}

