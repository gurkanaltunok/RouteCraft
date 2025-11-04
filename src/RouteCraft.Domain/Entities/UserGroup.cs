namespace RouteCraft.Domain.Entities;

public class UserGroup
{
    public string UserID { get; set; } = string.Empty;
    public int GroupID { get; set; }

    // Navigation Properties
    public AppUser User { get; set; } = null!;
    public Group Group { get; set; } = null!;
}

