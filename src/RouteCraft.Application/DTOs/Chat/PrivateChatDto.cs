using System.Text.Json.Serialization;

namespace RouteCraft.Application.DTOs.Chat;

public class PrivateChatDto
{
    [JsonPropertyName("privateChatID")]
    public int PrivateChatID { get; set; }
    
    [JsonPropertyName("user1Id")]
    public string User1Id { get; set; } = string.Empty;
    
    [JsonPropertyName("user1Name")]
    public string User1Name { get; set; } = string.Empty;
    
    [JsonPropertyName("user1ImageUrl")]
    public string? User1ImageUrl { get; set; }
    
    [JsonPropertyName("user2Id")]
    public string User2Id { get; set; } = string.Empty;
    
    [JsonPropertyName("user2Name")]
    public string User2Name { get; set; } = string.Empty;
    
    [JsonPropertyName("user2ImageUrl")]
    public string? User2ImageUrl { get; set; }
    
    [JsonPropertyName("createdAt")]
    public DateTime CreatedAt { get; set; }
    
    [JsonPropertyName("unreadCount")]
    public int UnreadCount { get; set; }
    
    [JsonPropertyName("lastMessage")]
    public ChatMessageDto? LastMessage { get; set; }
    
    [JsonPropertyName("otherUser")]
    public PrivateChatUserDto? OtherUser { get; set; }
}

public class PrivateChatUserDto
{
    [JsonPropertyName("userId")]
    public string UserId { get; set; } = string.Empty;
    
    [JsonPropertyName("userName")]
    public string UserName { get; set; } = string.Empty;
    
    [JsonPropertyName("imageUrl")]
    public string? ImageUrl { get; set; }
}

