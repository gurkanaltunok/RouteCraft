using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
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

            _logger.LogInformation("Starting toxicity analysis for text: {TextPreview}...", 
                text.Length > 50 ? text.Substring(0, 50) : text);

            // Step 1: Translate text to English (also detects language automatically)
            var translationResult = await TranslateToEnglishAsync(text, cancellationToken);
            
            if (!translationResult.Success)
            {
                return new ToxicityAnalysisResult
                {
                    IsSuccess = false,
                    ErrorMessage = $"Translation failed: {translationResult.Error}"
                };
            }

            // Step 2: Analyze toxicity using ToxicBERT
            var toxicityScore = await AnalyzeWithToxicBertAsync(
                translationResult.TranslatedText!, 
                cancellationToken);

            if (toxicityScore < 0)
            {
                return new ToxicityAnalysisResult
                {
                    IsSuccess = false,
                    ErrorMessage = "Toxicity analysis failed"
                };
            }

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
            _logger.LogError(ex, "Error during toxicity analysis");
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
            _logger.LogError(ex, "Error calling Azure Translator API");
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

            var response = await _toxicBertApi.AnalyzeToxicityAsync(
                request: request,
                authorization: authorization,
                cancellationToken: cancellationToken);

            if (response == null || response.Count == 0 || response[0].Count == 0)
            {
                _logger.LogWarning("ToxicBERT returned empty response");
                return -1;
            }

            // ToxicBERT returns multiple labels (toxic, severe_toxic, obscene, etc.)
            // We'll use the highest toxicity score
            var maxToxicityScore = response[0]
                .Where(r => r.Label.ToLower().Contains("toxic"))
                .Select(r => r.Score)
                .DefaultIfEmpty(0)
                .Max();

            _logger.LogDebug("ToxicBERT analysis: MaxToxicityScore={Score}", maxToxicityScore);

            return maxToxicityScore;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error calling ToxicBERT API");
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

