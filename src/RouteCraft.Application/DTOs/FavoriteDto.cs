using System.Text.Json.Serialization;

namespace RouteCraft.Application.DTOs;

public class UserFavoriteTripDto
{
    [JsonPropertyName("userID")]
    public string UserID { get; set; } = string.Empty;
    [JsonPropertyName("travelPlanID")]
    public int TravelPlanID { get; set; }
    [JsonPropertyName("favoritedAt")]
    public DateTime FavoritedAt { get; set; }
    [JsonPropertyName("travelPlanTitle")]
    public string TravelPlanTitle { get; set; } = string.Empty;
}

public class CreateFavoriteDto
{
    [JsonPropertyName("travelPlanID")]
    public int TravelPlanID { get; set; }
}

