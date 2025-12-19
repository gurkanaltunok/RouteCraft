namespace RouteCraft.Domain.Entities;

public class Group
{
    public int GroupID { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int ActivityTypeID { get; set; }
    public bool IsDeleted { get; set; } = false;

    // Navigation Properties
    public ActivityType ActivityType { get; set; } = null!;
    public ICollection<UserGroup> Members { get; set; } = new List<UserGroup>();
    public ICollection<GroupComment> Comments { get; set; } = new List<GroupComment>();
    public ICollection<GroupChat> GroupChats { get; set; } = new List<GroupChat>();
    public ICollection<GroupEvent> Events { get; set; } = new List<GroupEvent>();
}

