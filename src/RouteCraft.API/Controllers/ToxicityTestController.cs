using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RouteCraft.Application.Common.Interfaces.Services;

namespace RouteCraft.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ToxicityTestController : ControllerBase
{
    private readonly IToxicityService _toxicityService;
    private readonly ILogger<ToxicityTestController> _logger;

    public ToxicityTestController(
        IToxicityService toxicityService,
        ILogger<ToxicityTestController> logger)
    {
        _toxicityService = toxicityService;
        _logger = logger;
    }

    [HttpPost("test")]
    [AllowAnonymous]
    public async Task<IActionResult> TestToxicity([FromBody] TestRequest request)
    {
        try
        {
            _logger.LogInformation("=== Testing Toxicity Analysis ===");
            _logger.LogInformation("Text: {Text}", request.Text);

            var result = await _toxicityService.AnalyzeTextAsync(request.Text);

            _logger.LogInformation("Result: Success={Success}, Score={Score}, Status={Status}", 
                result.IsSuccess, result.ToxicityScore, result.RecommendedStatus);

            return Ok(new
            {
                success = result.IsSuccess,
                toxicityScore = result.ToxicityScore,
                recommendedStatus = result.RecommendedStatus,
                errorMessage = result.ErrorMessage,
                detectedLanguage = result.DetectedLanguage,
                wasTranslated = result.WasTranslated
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error testing toxicity");
            return StatusCode(500, new { error = ex.Message, stackTrace = ex.StackTrace });
        }
    }

    public class TestRequest
    {
        public string Text { get; set; } = string.Empty;
    }
}
