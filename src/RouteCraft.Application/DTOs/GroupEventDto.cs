namespace RouteCraft.Application.DTOs;

public class GroupEventDto
{
    public int GroupEventID { get; set; }
    public int GroupID { get; set; }
    public string GroupName { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime EventDate { get; set; }
    public DateTime? EndDate { get; set; }
    public int TravelPlanID { get; set; }
    public string? TravelPlanTitle { get; set; }
    public string? TravelPlanDescription { get; set; }
    public string? TravelPlanCoverImageUrl { get; set; }
    public int CurrentParticipants { get; set; }
    public string CreatedByUserId { get; set; } = string.Empty;
    public string CreatedByUserName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public bool IsUserParticipating { get; set; }
}

public class CreateGroupEventDto
{
    public int GroupID { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime EventDate { get; set; }
    public DateTime? EndDate { get; set; }
    public int TravelPlanID { get; set; } // Route/TravelPlan to use for this event
}

public class GroupEventParticipantDto
{
    public int GroupEventParticipantID { get; set; }
    public int GroupEventID { get; set; }
    public string UserID { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public string? UserEmail { get; set; }
    public DateTime JoinedAt { get; set; }
}

