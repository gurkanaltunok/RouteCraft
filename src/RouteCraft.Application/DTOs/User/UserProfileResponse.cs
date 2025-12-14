namespace RouteCraft.Application.DTOs.User;

public class UserProfileResponse
{
    public string Id { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public bool EmailVerified { get; set; }
    public string? ProfileImageUrl { get; set; }
    public string? Bio { get; set; }
}




