using System.Text.Json.Serialization;

namespace RouteCraft.Application.DTOs.Chat;

public class ChatMessageDto
{
    [JsonPropertyName("chatMessageID")]
    public int ChatMessageID { get; set; }
    
    [JsonPropertyName("content")]
    public string Content { get; set; } = string.Empty;
    
    [JsonPropertyName("senderId")]
    public string SenderId { get; set; } = string.Empty;
    
    [JsonPropertyName("senderName")]
    public string SenderName { get; set; } = string.Empty;
    
    [JsonPropertyName("senderImageUrl")]
    public string? SenderImageUrl { get; set; }
    
    [JsonPropertyName("groupChatId")]
    public int? GroupChatId { get; set; }
    
    [JsonPropertyName("privateChatId")]
    public int? PrivateChatId { get; set; }
    
    [JsonPropertyName("sentAt")]
    public DateTime SentAt { get; set; }
    
    [JsonPropertyName("isRead")]
    public bool IsRead { get; set; }
}

public class CreateChatMessageDto
{
    [JsonPropertyName("content")]
    public string Content { get; set; } = string.Empty;
    
    [JsonPropertyName("groupChatId")]
    public int? GroupChatId { get; set; }
    
    [JsonPropertyName("privateChatId")]
    public int? PrivateChatId { get; set; }
}

