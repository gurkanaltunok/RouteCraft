using System.Text.Json.Serialization;

namespace RouteCraft.Application.Common.Interfaces.ExternalServices.HuggingFace.Models;

/// <summary>
/// Request model for ToxicBERT inference
/// </summary>
public class ToxicBertRequest
{
    [JsonPropertyName("inputs")]
    public string Inputs { get; set; } = string.Empty;
}

/// <summary>
/// Response from ToxicBERT model
/// </summary>
public class ToxicBertResponse
{
    [JsonPropertyName("label")]
    public string Label { get; set; } = string.Empty;
    
    [JsonPropertyName("score")]
    public float Score { get; set; }
}

