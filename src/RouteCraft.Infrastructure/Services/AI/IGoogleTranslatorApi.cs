using Refit;
using RouteCraft.Application.Common.Interfaces.ExternalServices.Google.Models;

namespace RouteCraft.Infrastructure.Services.AI;

/// <summary>
/// Refit interface for Google Translation API v2
/// </summary>
public interface IGoogleTranslatorApi
{
    /// <summary>
    /// Translates text from one language to another using Google Translation API
    /// </summary>
    /// <param name="key">Google API key</param>
    /// <param name="q">Text to translate</param>
    /// <param name="target">Target language code (e.g., 'en')</param>
    /// <param name="source">Source language code (optional, auto-detect if not provided)</param>
    /// <returns>Translation response with translated text and detected language</returns>
    [Get("/language/translate/v2")]
    Task<GoogleTranslatorResponse> TranslateAsync(
        [AliasAs("key")] string key,
        [AliasAs("q")] string q,
        [AliasAs("target")] string target,
        [AliasAs("source")] string? source = null,
        CancellationToken cancellationToken = default);
}
