using System.Text.Json.Serialization;
using RouteCraft.Domain.Enums;

namespace RouteCraft.Application.DTOs;

public class PendingCommentDto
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
    
    [JsonPropertyName("commentType")]
    public string CommentType { get; set; } = string.Empty; // "TravelPlan" or "Group"
    
    [JsonPropertyName("relatedEntityID")]
    public int RelatedEntityID { get; set; }
    
    [JsonPropertyName("relatedEntityTitle")]
    public string RelatedEntityTitle { get; set; } = string.Empty;
}

