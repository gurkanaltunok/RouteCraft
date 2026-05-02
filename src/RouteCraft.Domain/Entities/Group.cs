namespace RouteCraft.Domain.Entities;

public class Group
{
    public int GroupID { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool IsPublic { get; set; } = true; // Public by default
    public string CreatorId { get; set; } = string.Empty; // User who created the group
    public bool IsDeleted { get; set; } = false;

    // Navigation Properties
    public AppUser Creator { get; set; } = null!;
    public ICollection<UserGroup> Members { get; set; } = new List<UserGroup>();
    public ICollection<GroupComment> Comments { get; set; } = new List<GroupComment>();
    public ICollection<GroupChat> GroupChats { get; set; } = new List<GroupChat>();
    public ICollection<GroupEvent> Events { get; set; } = new List<GroupEvent>();
}

