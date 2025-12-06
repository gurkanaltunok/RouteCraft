namespace RouteCraft.Application.Common.Interfaces.Services;

/// <summary>
/// Service interface for analyzing text toxicity using AI
/// Supports both English and Turkish languages
/// </summary>
public interface IToxicityService
{
    /// <summary>
    /// Analyzes the toxicity level of a comment text
    /// Automatically detects language and translates if needed
    /// </summary>
    /// <param name="text">The comment text to analyze</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Toxicity analysis result with score and status</returns>
    Task<ToxicityAnalysisResult> AnalyzeTextAsync(string text, CancellationToken cancellationToken = default);
}

/// <summary>
/// Result of toxicity analysis
/// </summary>
public class ToxicityAnalysisResult
{
    /// <summary>
    /// Toxicity score from 0.0 (not toxic) to 1.0 (very toxic)
    /// </summary>
    public float ToxicityScore { get; set; }
    
    /// <summary>
    /// Recommended comment status based on toxicity score
    /// </summary>
    public Domain.Enums.CommentStatus RecommendedStatus { get; set; }
    
    /// <summary>
    /// Whether the analysis was successful
    /// </summary>
    public bool IsSuccess { get; set; }
    
    /// <summary>
    /// Error message if analysis failed
    /// </summary>
    public string? ErrorMessage { get; set; }
    
    /// <summary>
    /// Detected language of the original text
    /// </summary>
    public string? DetectedLanguage { get; set; }
    
    /// <summary>
    /// Whether the text was translated before analysis
    /// </summary>
    public bool WasTranslated { get; set; }
}

