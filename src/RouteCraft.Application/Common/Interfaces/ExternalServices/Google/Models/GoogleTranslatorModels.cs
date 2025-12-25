using System.Text.Json.Serialization;

namespace RouteCraft.Application.Common.Interfaces.ExternalServices.Google.Models;

/// <summary>
/// Request model for Google Translation API v2
/// </summary>
public class GoogleTranslatorRequest
{
    [JsonPropertyName("q")]
    public string Text { get; set; } = string.Empty;
    
    [JsonPropertyName("target")]
    public string Target { get; set; } = "en";
    
    [JsonPropertyName("source")]
    public string? Source { get; set; } // Optional, auto-detect if not provided
}

/// <summary>
/// Response from Google Translation API v2
/// </summary>
public class GoogleTranslatorResponse
{
    [JsonPropertyName("data")]
    public TranslationData? Data { get; set; }
}

public class TranslationData
{
    [JsonPropertyName("translations")]
    public List<GoogleTranslation>? Translations { get; set; }
}

public class GoogleTranslation
{
    [JsonPropertyName("translatedText")]
    public string TranslatedText { get; set; } = string.Empty;
    
    [JsonPropertyName("detectedSourceLanguage")]
    public string? DetectedSourceLanguage { get; set; }
}
