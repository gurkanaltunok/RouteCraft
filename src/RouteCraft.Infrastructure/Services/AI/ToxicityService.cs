using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Refit;
using RouteCraft.Application.Common.Interfaces.ExternalServices.Azure.Models;
using RouteCraft.Application.Common.Interfaces.ExternalServices.Google.Models;
using RouteCraft.Application.Common.Interfaces.ExternalServices.HuggingFace.Models;
using RouteCraft.Application.Common.Interfaces.Services;
using RouteCraft.Domain.Enums;

namespace RouteCraft.Infrastructure.Services.AI;

/// <summary>
/// Implementation of toxicity analysis service
/// Supports English and Turkish languages with automatic translation
/// Uses Google Translation API (fallback to Azure Translator if Google fails)
/// </summary>
public class ToxicityService : IToxicityService
{
    private readonly IGoogleTranslatorApi? _googleTranslatorApi;
    private readonly IAzureTranslatorApi? _azureTranslatorApi;
    private readonly IToxicBertApi _toxicBertApi;
    private readonly IConfiguration _configuration;
    private readonly ILogger<ToxicityService> _logger;
    
    private readonly string? _googleApiKey;
    private readonly string? _azureSubscriptionKey;
    private readonly string? _azureRegion;
    private readonly string _huggingFaceToken;
    
    private const float ToxicityThreshold = 0.5f; // Above this = Pending, below = Approved
    private const string TargetLanguage = "en"; // ToxicBERT works with English

    public ToxicityService(
        IGoogleTranslatorApi? googleTranslatorApi,
        IAzureTranslatorApi? azureTranslatorApi,
        IToxicBertApi toxicBertApi,
        IConfiguration configuration,
        ILogger<ToxicityService> logger)
    {
        _googleTranslatorApi = googleTranslatorApi;
        _azureTranslatorApi = azureTranslatorApi;
        _toxicBertApi = toxicBertApi;
        _configuration = configuration;
        _logger = logger;
        
        _googleApiKey = _configuration["GooglePlaces:ApiKey"];
        _azureSubscriptionKey = _configuration["AzureTranslator:SubscriptionKey"];
        _azureRegion = _configuration["AzureTranslator:Region"];
        _huggingFaceToken = _configuration["HuggingFace:ApiToken"] 
            ?? throw new InvalidOperationException("HuggingFace API Token is not configured");
        
        _logger.LogInformation("ToxicityService initialized. Google API: {HasGoogle}, Azure: {HasAzure}, Has HuggingFace Token: {HasToken}", 
            !string.IsNullOrEmpty(_googleApiKey), !string.IsNullOrEmpty(_azureSubscriptionKey), !string.IsNullOrEmpty(_huggingFaceToken));
    }

    public async Task<ToxicityAnalysisResult> AnalyzeTextAsync(
        string text, 
        CancellationToken cancellationToken = default)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return new ToxicityAnalysisResult
                {
                    IsSuccess = false,
                    ErrorMessage = "Text cannot be empty"
                };
            }

            _logger.LogInformation("=== Starting toxicity analysis ===");
            _logger.LogInformation("Text preview: {TextPreview} (Length: {Length})", 
                text.Length > 50 ? text.Substring(0, 50) : text, text.Length);

            // Step 1: Detect language and translate if needed (Turkish → English, English stays as is)
            _logger.LogInformation("Step 1: Detecting language and translating if needed...");
            var translationResult = await DetectAndTranslateIfNeededAsync(text, cancellationToken);
            
            if (!translationResult.Success)
            {
                _logger.LogWarning("❌ Language detection/translation failed: {Error}", translationResult.Error);
                return new ToxicityAnalysisResult
                {
                    IsSuccess = false,
                    ErrorMessage = $"Language detection/translation failed: {translationResult.Error}"
                };
            }
            
            _logger.LogInformation("✅ Language detection/translation successful. Detected language: {Language}, WasTranslated: {Translated}, Text for analysis preview: {Text}", 
                translationResult.DetectedLanguage, translationResult.WasTranslated, 
                translationResult.TranslatedText?.Length > 100 ? translationResult.TranslatedText.Substring(0, 100) + "..." : translationResult.TranslatedText);

            // Step 2: Analyze toxicity using ToxicBERT (requires English text)
            _logger.LogInformation("Step 2: Analyzing toxicity with ToxicBERT...");
            var toxicityScore = await AnalyzeWithToxicBertAsync(
                translationResult.TranslatedText!, 
                cancellationToken);

            if (toxicityScore < 0)
            {
                _logger.LogWarning("❌ Toxicity analysis returned negative score (-1), indicating API failure");
                return new ToxicityAnalysisResult
                {
                    IsSuccess = false,
                    ErrorMessage = "Toxicity analysis failed - API returned error",
                    DetectedLanguage = translationResult.DetectedLanguage,
                    WasTranslated = translationResult.WasTranslated
                };
            }
            
            _logger.LogInformation("✅ Toxicity analysis successful. Score: {Score}", toxicityScore);

            // Step 3: Determine comment status based on toxicity score
            var recommendedStatus = toxicityScore > ToxicityThreshold 
                ? CommentStatus.Pending   // Toxic → Requires moderator approval
                : CommentStatus.Approved; // Safe → Auto-approved

            _logger.LogInformation(
                "Toxicity analysis completed: Score={Score}, Status={Status}, Language={Language}, Translated={Translated}",
                toxicityScore, recommendedStatus, translationResult.DetectedLanguage, translationResult.WasTranslated);

            return new ToxicityAnalysisResult
            {
                ToxicityScore = toxicityScore,
                RecommendedStatus = recommendedStatus,
                IsSuccess = true,
                DetectedLanguage = translationResult.DetectedLanguage,
                WasTranslated = translationResult.WasTranslated
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ EXCEPTION during toxicity analysis. Exception Type: {Type}, Message: {Message}, InnerException: {InnerException}", 
                ex.GetType().Name, ex.Message, ex.InnerException?.Message);
            return new ToxicityAnalysisResult
            {
                IsSuccess = false,
                ErrorMessage = $"An error occurred: {ex.Message}"
            };
        }
    }

    /// <summary>
    /// Detects language and translates to English if needed
    /// Turkish comments → English translation
    /// English comments → No translation (used as-is)
    /// Other languages → English translation
    /// Uses Google Translation API first, falls back to Azure Translator if Google fails
    /// </summary>
    private async Task<TranslationResult> DetectAndTranslateIfNeededAsync(
        string text, 
        CancellationToken cancellationToken)
    {
        // Try Google Translation API first
        if (_googleTranslatorApi != null && !string.IsNullOrEmpty(_googleApiKey))
        {
            try
            {
                _logger.LogInformation("Calling Google Translation API for language detection and translation...");
                var response = await _googleTranslatorApi.TranslateAsync(
                    key: _googleApiKey,
                    q: text,
                    target: TargetLanguage,
                    source: null, // Auto-detect
                    cancellationToken: cancellationToken);

                if (response?.Data?.Translations != null && response.Data.Translations.Count > 0)
                {
                    var translation = response.Data.Translations[0];
                    var detectedLanguage = translation.DetectedSourceLanguage?.ToLower() ?? "unknown";
                    var translatedText = translation.TranslatedText;
                    
                    // Determine if translation was actually needed
                    var wasTranslated = detectedLanguage != "en";

                    if (wasTranslated)
                    {
                        _logger.LogInformation("✅ Google Translation: Language detected: {Language} (not English). Text translated to English.", detectedLanguage);
                    }
                    else
                    {
                        _logger.LogInformation("✅ Google Translation: Language detected: English. Using original text without translation.");
                        translatedText = text;
                    }

                    return new TranslationResult
                    {
                        Success = true,
                        TranslatedText = translatedText,
                        DetectedLanguage = detectedLanguage,
                        WasTranslated = wasTranslated
                    };
                }
                else
                {
                    _logger.LogWarning("Google Translation API returned empty or null translations. Response: {Response}", 
                        response != null ? "Has response but no translations" : "Null response");
                }
            }
            catch (Refit.ApiException apiEx)
            {
                _logger.LogWarning(apiEx, "Google Translation API failed. StatusCode: {StatusCode}, Content: {Content}. Falling back to Azure Translator.", 
                    apiEx.StatusCode, apiEx.Content);
                // Fall through to Azure Translator
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Error calling Google Translation API: {Message}. Falling back to Azure Translator.", ex.Message);
                // Fall through to Azure Translator
            }
        }

        // Fallback to Azure Translator
        if (_azureTranslatorApi != null && !string.IsNullOrEmpty(_azureSubscriptionKey) && !string.IsNullOrEmpty(_azureRegion))
        {
            try
            {
                var requestBody = new List<AzureTranslatorRequest>
                {
                    new AzureTranslatorRequest { Text = text }
                };

                _logger.LogInformation("Calling Azure Translator API for language detection and translation...");
                var response = await _azureTranslatorApi.TranslateAsync(
                    apiVersion: "3.0",
                    to: TargetLanguage,
                    request: requestBody,
                    subscriptionKey: _azureSubscriptionKey,
                    region: _azureRegion,
                    cancellationToken: cancellationToken);

                if (response == null || response.Count == 0)
                {
                    _logger.LogWarning("Azure Translator returned empty response");
                    return new TranslationResult { Success = false, Error = "Empty translation response" };
                }

                var translationResponse = response[0];
                var detectedLanguage = translationResponse.DetectedLanguage?.Language?.ToLower() ?? "unknown";
                var translatedText = translationResponse.Translations.FirstOrDefault()?.Text ?? text;
                
                var wasTranslated = detectedLanguage != "en";

                if (wasTranslated)
                {
                    _logger.LogInformation("✅ Azure Translation: Language detected: {Language} (not English). Text translated to English.", detectedLanguage);
                }
                else
                {
                    _logger.LogInformation("✅ Azure Translation: Language detected: English. Using original text without translation.");
                    translatedText = text;
                }

                return new TranslationResult
                {
                    Success = true,
                    TranslatedText = translatedText,
                    DetectedLanguage = detectedLanguage,
                    WasTranslated = wasTranslated
                };
            }
            catch (Refit.ApiException apiEx)
            {
                _logger.LogError(apiEx, "❌ Azure Translator API Exception. StatusCode: {StatusCode}, Content: {Content}", 
                    apiEx.StatusCode, apiEx.Content);
                return new TranslationResult 
                { 
                    Success = false, 
                    Error = $"Azure Translator API error: {apiEx.StatusCode} - {apiEx.Content}" 
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calling Azure Translator API. Exception type: {Type}, Message: {Message}", 
                    ex.GetType().Name, ex.Message);
                return new TranslationResult 
                { 
                    Success = false, 
                    Error = ex.Message 
                };
            }
        }

        // No translation service available
        _logger.LogError("No translation service available. Google and Azure Translator are both unavailable.");
        return new TranslationResult 
        { 
            Success = false, 
            Error = "No translation service available. Please configure Google Translation API or Azure Translator." 
        };
    }

    /// <summary>
    /// Analyzes text toxicity using ToxicBERT model
    /// </summary>
    private async Task<float> AnalyzeWithToxicBertAsync(
        string text, 
        CancellationToken cancellationToken)
    {
        var request = new ToxicBertRequest { Inputs = text };
        var authorization = $"Bearer {_huggingFaceToken}";

        var modelName = _configuration["HuggingFace:ToxicBertModel"] ?? "unitary/toxic-bert";
        _logger.LogInformation("Calling ToxicBERT API with model: {Model}, Text: {Text}", modelName, text);

        // Log full request details for debugging (always log before try)
        _logger.LogInformation("[DEBUG] ToxicBERT Request: URL=https://router.huggingface.co/hf-inference/models/{ModelName}, Authorization={Authorization}, Body={Body}",
            modelName, authorization, System.Text.Json.JsonSerializer.Serialize(request));

        try
        {
            var response = await _toxicBertApi.AnalyzeToxicityAsync(
                modelName: modelName,
                request: request,
                authorization: authorization,
                cancellationToken: cancellationToken);

            _logger.LogInformation("ToxicBERT API call completed. Response received: {HasResponse}, Count: {Count}",
                response != null, response?.Count ?? 0);

            if (response == null || response.Count == 0)
            {
                _logger.LogWarning("❌ ToxicBERT returned null or empty response array. Response: {Response}",
                    response == null ? "null" : $"Count={response.Count}");
                return -1;
            }
            
            if (response[0] == null || response[0].Count == 0)
            {
                _logger.LogWarning("❌ ToxicBERT returned empty label array. Response[0]: {Response}", 
                    response[0] == null ? "null" : $"Count={response[0].Count}");
                return -1;
            }

            _logger.LogInformation("✅ ToxicBERT response received. Items: {ItemCount}", response[0].Count);
            
            // Log all labels for debugging
            var allLabels = response[0].Select(r => new { r.Label, r.Score }).ToList();
            _logger.LogInformation("All labels from ToxicBERT: {Labels}", 
                string.Join(", ", allLabels.Select(s => $"{s.Label}={s.Score:F4}")));
            
            // ToxicBERT returns multiple labels (toxic, severe_toxic, obscene, threat, insult, identity_hate)
            // Label format can be: "toxic", "LABEL_1", "severe_toxic", etc.
            // We'll use the highest toxicity score among toxic-related labels
            var toxicScores = response[0]
                .Where(r => r.Label != null)
                .Select(r => new { 
                    Label = r.Label, 
                    Score = r.Score,
                    LabelLower = r.Label.ToLower()
                })
                .Where(r => 
                    r.LabelLower.Contains("toxic") || 
                    r.LabelLower.Contains("threat") ||
                    r.LabelLower.Contains("insult") ||
                    r.LabelLower.Contains("obscene") ||
                    r.LabelLower.Contains("identity_hate") ||
                    r.LabelLower.Contains("identity-hate") ||
                    r.LabelLower == "label_1" || // Some models use LABEL_1 for toxic
                    r.LabelLower == "label_2" || // Some models use LABEL_2 for severe_toxic
                    (r.LabelLower.StartsWith("label_") && r.Score > 0.5) // High score labels are likely toxic
                )
                .ToList();
            
            _logger.LogInformation("Found {Count} toxic-related labels: {Labels}", 
                toxicScores.Count,
                string.Join(", ", toxicScores.Select(s => $"{s.Label}={s.Score:F4}")));
            
            // Calculate max toxicity score
            // If toxic labels found, use max from toxic labels
            // Otherwise, if all labels have low scores, use max from all labels
            // But prioritize labels that are explicitly toxic
            float maxToxicityScore;
            if (toxicScores.Count > 0)
            {
                maxToxicityScore = toxicScores.Select(s => s.Score).Max();
            }
            else
            {
                // Fallback: use max score from all labels (but this should be rare)
                maxToxicityScore = response[0].Select(r => r.Score).DefaultIfEmpty(0).Max();
                _logger.LogWarning("No explicit toxic labels found, using max score from all labels: {Score}", maxToxicityScore);
            }

            _logger.LogInformation("✅ ToxicBERT analysis complete. MaxToxicityScore: {Score:F4}", maxToxicityScore);

            return maxToxicityScore;
        }
        catch (Refit.ApiException apiEx)
        {
            _logger.LogError(apiEx, "❌ Refit.ApiException during ToxicBERT analysis. StatusCode: {StatusCode}, Content: {Content}", apiEx.StatusCode, apiEx.Content);
            return -1;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Exception occurred during ToxicBERT analysis");
            return -1;
        }
    }

    /// <summary>
    /// Internal helper class for translation results
    /// </summary>
    private class TranslationResult
    {
        public bool Success { get; set; }
        public string? TranslatedText { get; set; }
        public string? DetectedLanguage { get; set; }
        public bool WasTranslated { get; set; }
        public string? Error { get; set; }
    }
}

