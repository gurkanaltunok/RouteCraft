using System.Text.Json.Serialization;

namespace RouteCraft.Application.Common.Interfaces.ExternalServices.Azure.Models;

/// <summary>
/// Request model for Azure Translator API
/// </summary>
public class AzureTranslatorRequest
{
    [JsonPropertyName("Text")]
    public string Text { get; set; } = string.Empty;
}

/// <summary>
/// Response from Azure Translator API
/// </summary>
public class AzureTranslatorResponse
{
    [JsonPropertyName("detectedLanguage")]
    public DetectedLanguage? DetectedLanguage { get; set; }
    
    [JsonPropertyName("translations")]
    public List<Translation> Translations { get; set; } = new();
}

public class DetectedLanguage
{
    [JsonPropertyName("language")]
    public string Language { get; set; } = string.Empty;
    
    [JsonPropertyName("score")]
    public float Score { get; set; }
}

public class Translation
{
    [JsonPropertyName("text")]
    public string Text { get; set; } = string.Empty;
    
    [JsonPropertyName("to")]
    public string To { get; set; } = string.Empty;
}

