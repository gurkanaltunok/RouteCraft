using NetTopologySuite.Geometries;

namespace RouteCraft.Domain.Entities;

public class Activity
{
    public int ActivityID { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public string LocationName { get; set; } = string.Empty;
    public Point Location { get; set; } = null!;
    public int DailyPlanID { get; set; }

    // Navigation Properties
    public DailyPlan DailyPlan { get; set; } = null!;
}

