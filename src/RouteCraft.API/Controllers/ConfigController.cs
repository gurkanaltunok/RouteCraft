using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace RouteCraft.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ConfigController : ControllerBase
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<ConfigController> _logger;
    private readonly HttpClient _httpClient;

    public ConfigController(IConfiguration configuration, ILogger<ConfigController> logger, IHttpClientFactory httpClientFactory)
    {
        _configuration = configuration;
        _logger = logger;
        _httpClient = httpClientFactory.CreateClient();
    }

    /// <summary>
    /// Get Google Places API Key for frontend use
    /// </summary>
    [HttpGet("google-places-api-key")]
    [AllowAnonymous]
    public ActionResult<object> GetGooglePlacesApiKey()
    {
        try
        {
            var apiKey = _configuration["GooglePlaces:ApiKey"];
            if (string.IsNullOrEmpty(apiKey))
            {
                _logger.LogWarning("Google Places API Key not found in configuration");
                return BadRequest(new { message = "Google Places API Key not configured" });
            }

            return Ok(new { apiKey });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving Google Places API Key");
            return StatusCode(500, new { message = "An error occurred while retrieving API key" });
        }
    }

    /// <summary>
    /// Search places using Google Places API (proxy endpoint to avoid CORS)
    /// </summary>
    [HttpGet("search-places")]
    [AllowAnonymous]
    public async Task<ActionResult<object>> SearchPlaces([FromQuery] string query, [FromQuery] double? latitude, [FromQuery] double? longitude, [FromQuery] int? radius)
    {
        try
        {
            var apiKey = _configuration["GooglePlaces:ApiKey"];
            if (string.IsNullOrEmpty(apiKey))
            {
                _logger.LogWarning("Google Places API Key not found in configuration");
                return BadRequest(new { message = "Google Places API Key not configured" });
            }

            if (string.IsNullOrWhiteSpace(query))
            {
                return BadRequest(new { message = "Query parameter is required" });
            }

            // Build location bias
            var locationBias = "";
            if (latitude.HasValue && longitude.HasValue)
            {
                locationBias = $"&location={latitude.Value},{longitude.Value}&radius={radius ?? 50000}";
            }
            else
            {
                // Default to KKTC/Turkey region
                locationBias = "&location=35.1856,33.3823&radius=200000";
            }

            // Google Places API Text Search
            var url = $"https://maps.googleapis.com/maps/api/place/textsearch/json?query={Uri.EscapeDataString(query)}{locationBias}&key={apiKey}";

            _logger.LogInformation("Searching Google Places API with URL: {Url}", url.Replace(apiKey, "API_KEY_HIDDEN"));

            var response = await _httpClient.GetAsync(url);
            var content = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogError("Google Places API returned error: {StatusCode}, {Content}", response.StatusCode, content);
                return StatusCode((int)response.StatusCode, new { message = "Error calling Google Places API", details = content });
            }

            // Return the JSON response directly as JSON
            return Content(content, "application/json");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error searching places");
            return StatusCode(500, new { message = "An error occurred while searching places", error = ex.Message });
        }
    }
}

