using System.Text.Json.Serialization;
using RouteCraft.Domain.Enums;

namespace RouteCraft.Application.DTOs.Notification;

public class NotificationDto
{
    [JsonPropertyName("notificationID")]
    public int NotificationID { get; set; }
    
    [JsonPropertyName("type")]
    public NotificationType Type { get; set; }
    
    [JsonPropertyName("title")]
    public string Title { get; set; } = string.Empty;
    
    [JsonPropertyName("message")]
    public string Message { get; set; } = string.Empty;
    
    [JsonPropertyName("relatedEntityId")]
    public string? RelatedEntityId { get; set; }
    
    [JsonPropertyName("isRead")]
    public bool IsRead { get; set; }
    
    [JsonPropertyName("createdAt")]
    public DateTime CreatedAt { get; set; }
}

public class CreateNotificationDto
{
    [JsonPropertyName("userId")]
    public string UserId { get; set; } = string.Empty;
    
    [JsonPropertyName("type")]
    public NotificationType Type { get; set; }
    
    [JsonPropertyName("title")]
    public string Title { get; set; } = string.Empty;
    
    [JsonPropertyName("message")]
    public string Message { get; set; } = string.Empty;
    
    [JsonPropertyName("relatedEntityId")]
    public string? RelatedEntityId { get; set; }
}

