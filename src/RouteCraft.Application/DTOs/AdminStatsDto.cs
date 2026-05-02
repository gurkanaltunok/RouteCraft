namespace RouteCraft.Application.DTOs;

public class AdminStatsDto
{
    public int PendingComments { get; set; }
    public int TotalUsers { get; set; }
    public int TotalRoutes { get; set; }
    public int TotalGroups { get; set; }
    public int ActiveUsers { get; set; }
    public int TotalComments { get; set; }
    public int VerifiedUsers { get; set; }
    public int InactiveUsers { get; set; }
    public int ApprovedComments { get; set; }
    public int RejectedComments { get; set; }
    public int TripRoutes { get; set; }
    public int HikingRoutes { get; set; }
    public int TotalRatings { get; set; }
    public decimal AverageRating { get; set; }
    public int TotalGroupMembers { get; set; }
}

