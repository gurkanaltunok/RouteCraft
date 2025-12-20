using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Refit;
using RouteCraft.Application.Common.Interfaces.ExternalServices.Azure.Models;
using RouteCraft.Application.Common.Interfaces.ExternalServices.HuggingFace.Models;
using RouteCraft.Application.Common.Interfaces.Services;
using RouteCraft.Domain.Enums;

namespace RouteCraft.Infrastructure.Services.AI;

/// <summary>
/// Implementation of toxicity analysis service
/// Supports English and Turkish languages with automatic translation
/// </summary>
public class ToxicityService : IToxicityService
{
    private readonly IAzureTranslatorApi _translatorApi;
    private readonly IToxicBertApi _toxicBertApi;
    private readonly IConfiguration _configuration;
    private readonly ILogger<ToxicityService> _logger;
    
    private readonly string _azureSubscriptionKey;
    private readonly string _azureRegion;
    private readonly string _huggingFaceToken;
    
    private const float ToxicityThreshold = 0.5f; // Above this = Pending, below = Approved
    private const string TargetLanguage = "en"; // ToxicBERT works with English

    public ToxicityService(
        IAzureTranslatorApi translatorApi,
        IToxicBertApi toxicBertApi,
        IConfiguration configuration,
        ILogger<ToxicityService> logger)
    {
        _translatorApi = translatorApi;
        _toxicBertApi = toxicBertApi;
        _configuration = configuration;
        _logger = logger;
        
        _azureSubscriptionKey = _configuration["AzureTranslator:SubscriptionKey"] 
            ?? throw new InvalidOperationException("Azure Translator Subscription Key is not configured");
        _azureRegion = _configuration["AzureTranslator:Region"] 
            ?? throw new InvalidOperationException("Azure Translator Region is not configured");
        _huggingFaceToken = _configuration["HuggingFace:ApiToken"] 
            ?? throw new InvalidOperationException("HuggingFace API Token is not configured");
        
        _logger.LogInformation("ToxicityService initialized. Azure Region: {Region}, Has HuggingFace Token: {HasToken}", 
            _azureRegion, !string.IsNullOrEmpty(_huggingFaceToken));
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

            // Step 1: Translate text to English (also detects language automatically)
            _logger.LogInformation("Step 1: Translating text to English...");
            var translationResult = await TranslateToEnglishAsync(text, cancellationToken);
            
            if (!translationResult.Success)
            {
                _logger.LogWarning("❌ Translation failed: {Error}", translationResult.Error);
                return new ToxicityAnalysisResult
                {
                    IsSuccess = false,
                    ErrorMessage = $"Translation failed: {translationResult.Error}"
                };
            }
            
            _logger.LogInformation("✅ Translation successful. Detected language: {Language}, WasTranslated: {Translated}, Translated text preview: {Text}", 
                translationResult.DetectedLanguage, translationResult.WasTranslated, 
                translationResult.TranslatedText?.Length > 100 ? translationResult.TranslatedText.Substring(0, 100) + "..." : translationResult.TranslatedText);

            // Step 2: Analyze toxicity using ToxicBERT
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
                    ErrorMessage = "Toxicity analysis failed - API returned error"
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
    /// Translates text to English if needed (detects language automatically)
    /// </summary>
    private async Task<TranslationResult> TranslateToEnglishAsync(
        string text, 
        CancellationToken cancellationToken)
    {
        try
        {
            var requestBody = new List<AzureTranslatorRequest>
            {
                new AzureTranslatorRequest { Text = text }
            };

            var response = await _translatorApi.TranslateAsync(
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
            var detectedLanguage = translationResponse.DetectedLanguage?.Language ?? "unknown";
            var translatedText = translationResponse.Translations.FirstOrDefault()?.Text ?? text;
            var wasTranslated = detectedLanguage.ToLower() != TargetLanguage;

            _logger.LogDebug(
                "Translation result: Language={Language}, WasTranslated={WasTranslated}", 
                detectedLanguage, 
                wasTranslated);

            return new TranslationResult
            {
                Success = true,
                TranslatedText = translatedText,
                DetectedLanguage = detectedLanguage,
                WasTranslated = wasTranslated
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error calling Azure Translator API. Exception type: {Type}, Message: {Message}, InnerException: {InnerException}", 
                ex.GetType().Name, ex.Message, ex.InnerException?.Message);
            return new TranslationResult 
            { 
                Success = false, 
                Error = ex.Message 
            };
        }
    }

    /// <summary>
    /// Analyzes text toxicity using ToxicBERT model
    /// </summary>
    private async Task<float> AnalyzeWithToxicBertAsync(
        string text, 
        CancellationToken cancellationToken)
    {
        try
        {
            var request = new ToxicBertRequest { Inputs = text };
            var authorization = $"Bearer {_huggingFaceToken}";

            var modelName = _configuration["HuggingFace:ToxicBertModel"] ?? "unitary/toxic-bert";
            _logger.LogInformation("Calling ToxicBERT API with model: {Model}, Text: {Text}", modelName, text);
            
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
            // We'll use the highest toxicity score among toxic-related labels
            var toxicScores = response[0]
                .Where(r => r.Label != null && (
                    r.Label.ToLower().Contains("toxic") || 
                    r.Label.ToLower().Contains("threat") ||
                    r.Label.ToLower().Contains("insult") ||
                    r.Label.ToLower().Contains("obscene") ||
                    r.Label.ToLower().Contains("identity_hate") ||
                    r.Label.ToLower().Contains("identity-hate")
                ))
                .Select(r => new { r.Label, r.Score })
                .ToList();
            
            _logger.LogInformation("Found {Count} toxic-related labels: {Labels}", 
                toxicScores.Count,
                string.Join(", ", toxicScores.Select(s => $"{s.Label}={s.Score:F4}")));
            
            // If no toxic labels found, use the maximum score from all labels as a fallback
            var maxToxicityScore = toxicScores.Count > 0
                ? toxicScores.Select(s => s.Score).Max()
                : response[0].Select(r => r.Score).DefaultIfEmpty(0).Max();

            _logger.LogInformation("✅ ToxicBERT analysis complete. MaxToxicityScore: {Score:F4}", maxToxicityScore);

            return maxToxicityScore;
        }
        catch (Refit.ApiException apiEx)
        {
            _logger.LogError(apiEx, "HuggingFace API error. StatusCode: {StatusCode}, ReasonPhrase: {ReasonPhrase}, Content: {Content}", 
                apiEx.StatusCode, apiEx.ReasonPhrase, apiEx.Content);
            return -1;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error calling ToxicBERT API. Exception type: {Type}, Message: {Message}, InnerException: {InnerException}, StackTrace: {StackTrace}", 
                ex.GetType().Name, ex.Message, ex.InnerException?.Message, ex.StackTrace);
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

