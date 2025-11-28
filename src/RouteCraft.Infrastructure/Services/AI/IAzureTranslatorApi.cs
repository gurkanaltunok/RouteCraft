using Refit;
using RouteCraft.Application.Common.Interfaces.ExternalServices.Azure.Models;

namespace RouteCraft.Infrastructure.Services.AI;

/// <summary>
/// Refit interface for Azure Translator API
/// </summary>
public interface IAzureTranslatorApi
{
    /// <summary>
    /// Translates text from one language to another
    /// </summary>
    /// <param name="apiVersion">API version</param>
    /// <param name="to">Target language code (e.g., 'en')</param>
    /// <param name="request">Array of text to translate</param>
    /// <param name="subscriptionKey">Azure subscription key</param>
    /// <param name="region">Azure region</param>
    /// <returns>Translation response with detected language and translated text</returns>
    [Post("/translate")]
    Task<List<AzureTranslatorResponse>> TranslateAsync(
        [AliasAs("api-version")] string apiVersion,
        [AliasAs("to")] string to,
        [Body] List<AzureTranslatorRequest> request,
        [Header("Ocp-Apim-Subscription-Key")] string subscriptionKey,
        [Header("Ocp-Apim-Subscription-Region")] string region,
        CancellationToken cancellationToken = default);
}

