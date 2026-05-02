using Microsoft.AspNetCore.Identity;
using RouteCraft.Domain.Entities;

namespace RouteCraft.API.Data;

public static class SeedData
{
    public static async Task SeedAdminUser(UserManager<AppUser> userManager, RoleManager<Role> roleManager)
    {
        var adminEmail = "admin@routecraft.com";
        var adminUser = await userManager.FindByEmailAsync(adminEmail);

        if (adminUser == null)
        {
            adminUser = new AppUser
            {
                UserName = "admin",
                Email = adminEmail,
                EmailConfirmed = true,
                IsActive = true
            };
            var result = await userManager.CreateAsync(adminUser, "Admin123!");
            if (result.Succeeded)
            {
                var userRoleExists = await roleManager.RoleExistsAsync("User");
                if (!userRoleExists)
                {
                    var userRole = new Role { Name = "User", RoleID = 1 };
                    userRole.Id = "1";
                    userRole.NormalizedName = "USER";
                    await roleManager.CreateAsync(userRole);
                }
            }
        }
    }
}

