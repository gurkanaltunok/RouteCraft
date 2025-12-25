using Refit;
using RouteCraft.Application.Common.Interfaces.ExternalServices.HuggingFace.Models;

namespace RouteCraft.Infrastructure.Services.AI;

/// <summary>
/// Refit interface for HuggingFace ToxicBERT API
/// </summary>
public interface IToxicBertApi
{
    /// <summary>
    /// Analyzes text for toxicity using ToxicBERT model
    /// </summary>
    /// <param name="modelName">Model name (e.g., unitary/toxic-bert)</param>
    /// <param name="request">Text to analyze</param>
    /// <param name="authorization">Bearer token for HuggingFace API</param>
    /// <returns>Array of toxicity labels with scores</returns>
    [Post("/hf-inference/models/{modelName}")]
    Task<List<List<ToxicBertResponse>>> AnalyzeToxicityAsync(
        [AliasAs("modelName")] string modelName,
        [Body] ToxicBertRequest request,
        [Header("Authorization")] string authorization,
        CancellationToken cancellationToken = default);
}

