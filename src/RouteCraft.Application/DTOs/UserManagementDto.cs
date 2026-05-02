namespace RouteCraft.Application.DTOs;

public class UserManagementDto
{
    public string UserId { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public bool EmailConfirmed { get; set; }
    public DateTime? CreatedAt { get; set; }
    public int TravelPlanCount { get; set; }
    public int CommentCount { get; set; }
    public List<string> Roles { get; set; } = new List<string>();
}

