namespace RouteCraft.Domain.Entities;

public class DailyPlan
{
    public int DailyPlanID { get; set; }
    public int DayNumber { get; set; }
    public int TravelPlanID { get; set; }

    // Navigation Properties
    public TravelPlan TravelPlan { get; set; } = null!;
    public ICollection<Activity> Activities { get; set; } = new List<Activity>();
}

