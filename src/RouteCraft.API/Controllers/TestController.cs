using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using RouteCraft.Domain.Entities;

namespace RouteCraft.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TestController : ControllerBase
{
    private readonly UserManager<AppUser> _userManager;
    private readonly RoleManager<Role> _roleManager;
    private readonly ILogger<TestController> _logger;

    public TestController(
        UserManager<AppUser> userManager,
        RoleManager<Role> roleManager,
        ILogger<TestController> logger)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _logger = logger;
    }

    /// <summary>
    /// Test endpoint to check and fix admin role (for development only)
    /// </summary>
    [HttpPost("fix-admin-role")]
    public async Task<IActionResult> FixAdminRole()
    {
        try
        {
            var adminEmail = "admin@routecraft.com";
            var adminUser = await _userManager.FindByEmailAsync(adminEmail);

            if (adminUser == null)
            {
                return NotFound(new { message = "Admin user not found" });
            }

            // Ensure Admin role exists
            var roleExists = await _roleManager.RoleExistsAsync("Admin");
            if (!roleExists)
            {
                await _roleManager.CreateAsync(new Role { Name = "Admin" });
                _logger.LogInformation("Admin role created");
            }

            // Check current roles
            var currentRoles = await _userManager.GetRolesAsync(adminUser);
            
            // Add Admin role if not present
            if (!currentRoles.Contains("Admin"))
            {
                await _userManager.AddToRoleAsync(adminUser, "Admin");
                _logger.LogInformation("Admin role added to admin user");
            }

            // Get updated roles
            var updatedRoles = await _userManager.GetRolesAsync(adminUser);

            return Ok(new
            {
                message = "Admin role fixed",
                userId = adminUser.Id,
                email = adminUser.Email,
                roles = updatedRoles
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fixing admin role");
            return StatusCode(500, new { message = "Error fixing admin role", error = ex.Message });
        }
    }

    /// <summary>
    /// Check admin user roles
    /// </summary>
    [HttpGet("check-admin-role")]
    public async Task<IActionResult> CheckAdminRole()
    {
        try
        {
            var adminEmail = "admin@routecraft.com";
            var adminUser = await _userManager.FindByEmailAsync(adminEmail);

            if (adminUser == null)
            {
                return NotFound(new { message = "Admin user not found" });
            }

            var roles = await _userManager.GetRolesAsync(adminUser);
            var roleExists = await _roleManager.RoleExistsAsync("Admin");

            return Ok(new
            {
                userId = adminUser.Id,
                email = adminUser.Email,
                roles = roles,
                hasAdminRole = roles.Contains("Admin"),
                adminRoleExists = roleExists
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking admin role");
            return StatusCode(500, new { message = "Error checking admin role", error = ex.Message });
        }
    }
}

