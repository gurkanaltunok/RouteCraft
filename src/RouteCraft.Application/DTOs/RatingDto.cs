using System.Text.Json.Serialization;

namespace RouteCraft.Application.DTOs;

public class TravelPlanRatingDto
{
    [JsonPropertyName("ratingID")]
    public int RatingID { get; set; }
    [JsonPropertyName("stars")]
    public int Stars { get; set; }
    [JsonPropertyName("timestamp")]
    public DateTime Timestamp { get; set; }
    [JsonPropertyName("userID")]
    public string UserID { get; set; } = string.Empty;
    [JsonPropertyName("userName")]
    public string UserName { get; set; } = string.Empty;
    [JsonPropertyName("travelPlanID")]
    public int TravelPlanID { get; set; }
}

public class CreateTravelPlanRatingDto
{
    [JsonPropertyName("travelPlanID")]
    public int TravelPlanID { get; set; }
    [JsonPropertyName("stars")]
    public int Stars { get; set; }
}

public class UpdateTravelPlanRatingDto
{
    [JsonPropertyName("stars")]
    public int Stars { get; set; }
}

