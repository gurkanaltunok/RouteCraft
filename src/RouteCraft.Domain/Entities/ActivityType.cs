namespace RouteCraft.Domain.Entities;

public class ActivityType
{
    public int ActivityTypeID { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? IconUrl { get; set; }

    // Navigation Properties
    public ICollection<Group> Groups { get; set; } = new List<Group>();
}

