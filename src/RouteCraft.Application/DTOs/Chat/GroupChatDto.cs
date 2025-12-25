using System.Text.Json.Serialization;

namespace RouteCraft.Application.DTOs.Chat;

public class GroupChatDto
{
    [JsonPropertyName("groupChatID")]
    public int GroupChatID { get; set; }
    
    [JsonPropertyName("groupID")]
    public int GroupID { get; set; }
    
    [JsonPropertyName("groupName")]
    public string GroupName { get; set; } = string.Empty;
    
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;
    
    [JsonPropertyName("description")]
    public string? Description { get; set; }
    
    [JsonPropertyName("chatType")]
    public string ChatType { get; set; } = "Discussion"; // "Discussion" veya "Announcement"
    
    [JsonPropertyName("isAdminOnly")]
    public bool IsAdminOnly { get; set; }
    
    [JsonPropertyName("isUserAdmin")]
    public bool IsUserAdmin { get; set; } // Kullanıcı bu grubun admini mi?
    
    [JsonPropertyName("createdAt")]
    public DateTime CreatedAt { get; set; }
    
    [JsonPropertyName("participantCount")]
    public int ParticipantCount { get; set; }
    
    [JsonPropertyName("unreadCount")]
    public int UnreadCount { get; set; }
    
    [JsonPropertyName("lastMessage")]
    public ChatMessageDto? LastMessage { get; set; }
}

public class CreateGroupChatDto
{
    [JsonPropertyName("groupID")]
    public int GroupID { get; set; }
    
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;
    
    [JsonPropertyName("description")]
    public string? Description { get; set; }
}

