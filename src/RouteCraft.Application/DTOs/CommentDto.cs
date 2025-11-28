using RouteCraft.Domain.Enums;

namespace RouteCraft.Application.DTOs;

public class TravelPlanCommentDto
{
    public int CommentID { get; set; }
    public string Text { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; }
    public CommentStatus Status { get; set; }
    public float? ToxicityScore { get; set; }
    public string AuthorID { get; set; } = string.Empty;
    public string? AuthorName { get; set; }
    public string? AuthorEmail { get; set; }
    public int TravelPlanID { get; set; }
}

public class CreateTravelPlanCommentDto
{
    public string Text { get; set; } = string.Empty;
    public int TravelPlanID { get; set; }
}

public class GroupCommentDto
{
    public int GroupCommentID { get; set; }
    public string Text { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; }
    public CommentStatus Status { get; set; }
    public float? ToxicityScore { get; set; }
    public string AuthorID { get; set; } = string.Empty;
    public string? AuthorName { get; set; }
    public string? AuthorEmail { get; set; }
    public int GroupID { get; set; }
}

public class CreateGroupCommentDto
{
    public string Text { get; set; } = string.Empty;
    public int GroupID { get; set; }
}

