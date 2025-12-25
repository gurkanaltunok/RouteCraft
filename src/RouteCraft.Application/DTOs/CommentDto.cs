using System.Text.Json.Serialization;
using RouteCraft.Domain.Enums;

namespace RouteCraft.Application.DTOs;

public class TravelPlanCommentDto
{
    [JsonPropertyName("commentID")]
    public int CommentID { get; set; }
    [JsonPropertyName("text")]
    public string Text { get; set; } = string.Empty;
    [JsonPropertyName("timestamp")]
    public DateTime Timestamp { get; set; }
    [JsonPropertyName("status")]
    public CommentStatus Status { get; set; }
    [JsonPropertyName("toxicityScore")]
    public float? ToxicityScore { get; set; }
    [JsonPropertyName("authorID")]
    public string AuthorID { get; set; } = string.Empty;
    [JsonPropertyName("authorName")]
    public string? AuthorName { get; set; }
    [JsonPropertyName("authorEmail")]
    public string? AuthorEmail { get; set; }
    [JsonPropertyName("authorImageUrl")]
    public string? AuthorImageUrl { get; set; }
    [JsonPropertyName("travelPlanID")]
    public int TravelPlanID { get; set; }
}

public class CreateTravelPlanCommentDto
{
    [JsonPropertyName("text")]
    public string Text { get; set; } = string.Empty;
    [JsonPropertyName("travelPlanID")]
    public int TravelPlanID { get; set; }
}