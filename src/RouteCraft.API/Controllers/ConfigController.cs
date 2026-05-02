using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Concurrent;
using System.Linq;

namespace RouteCraft.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ConfigController : ControllerBase
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<ConfigController> _logger;
    private readonly HttpClient _httpClient;

    // In-memory cache for weather data (key: "lat_lon", value: { data, timestamp })
    private static readonly ConcurrentDictionary<string, (string Data, DateTime Timestamp)> _weatherCache = new();
    private static readonly object _cacheLock = new();
    private const int CACHE_DURATION_MINUTES = 10;
    private const double COORDINATE_ROUNDING = 0.01; // Round coordinates to ~1km for cache key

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

    /// <summary>
    /// Get place details using Google Places API (proxy endpoint to avoid CORS)
    /// </summary>
    [HttpGet("place-details")]
    [AllowAnonymous]
    public async Task<ActionResult<object>> GetPlaceDetails([FromQuery] string placeId)
    {
        try
        {
            var apiKey = _configuration["GooglePlaces:ApiKey"];
            if (string.IsNullOrEmpty(apiKey))
            {
                _logger.LogWarning("Google Places API Key not found in configuration");
                return BadRequest(new { message = "Google Places API Key not configured" });
            }

            if (string.IsNullOrWhiteSpace(placeId))
            {
                return BadRequest(new { message = "placeId parameter is required" });
            }

            // Google Places API Place Details
            var fields = "name,formatted_address,formatted_phone_number,opening_hours,rating,user_ratings_total,photos,reviews,website,url,types,price_level,geometry";
            var url = $"https://maps.googleapis.com/maps/api/place/details/json?place_id={Uri.EscapeDataString(placeId)}&fields={fields}&key={apiKey}";

            _logger.LogInformation("Fetching place details from Google Places API for placeId: {PlaceId}", placeId);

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
            _logger.LogError(ex, "Error fetching place details");
            return StatusCode(500, new { message = "An error occurred while fetching place details", error = ex.Message });
        }
    }

    /// <summary>
    /// Get place photo from Google Places API (proxy endpoint to avoid CORS and hide API key)
    /// </summary>
    [HttpGet("place-photo")]
    [AllowAnonymous]
    public async Task<ActionResult> GetPlacePhoto([FromQuery] string photoReference, [FromQuery] int maxWidth = 400)
    {
        try
        {
            var apiKey = _configuration["GooglePlaces:ApiKey"];
            if (string.IsNullOrEmpty(apiKey))
            {
                _logger.LogWarning("Google Places API Key not found in configuration");
                return BadRequest(new { message = "Google Places API Key not configured" });
            }

            if (string.IsNullOrWhiteSpace(photoReference))
            {
                return BadRequest(new { message = "photoReference parameter is required" });
            }

            // Google Places API Photo
            var url = $"https://maps.googleapis.com/maps/api/place/photo?maxwidth={maxWidth}&photoreference={Uri.EscapeDataString(photoReference)}&key={apiKey}";

            var response = await _httpClient.GetAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogError("Google Places Photo API returned error: {StatusCode}", response.StatusCode);
                return StatusCode((int)response.StatusCode, new { message = "Error fetching photo from Google Places API" });
            }

            var imageBytes = await response.Content.ReadAsByteArrayAsync();
            var contentType = response.Content.Headers.ContentType?.MediaType ?? "image/jpeg";

            return File(imageBytes, contentType);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching place photo");
            return StatusCode(500, new { message = "An error occurred while fetching place photo", error = ex.Message });
        }
    }

    /// <summary>
    /// Get weather data from OpenWeatherMap API (proxy endpoint with caching)
    /// </summary>
    [HttpGet("weather")]
    [AllowAnonymous]
    public async Task<ActionResult<object>> GetWeather([FromQuery] double lat, [FromQuery] double lon)
    {
        try
        {
            var apiKey = _configuration["OpenWeatherMap:ApiKey"];
            if (string.IsNullOrEmpty(apiKey))
            {
                _logger.LogWarning("OpenWeatherMap API Key not found in configuration");
                return BadRequest(new { message = "OpenWeatherMap API Key not configured" });
            }

            // Round coordinates for cache key (to group nearby requests)
            var roundedLat = Math.Round(lat / COORDINATE_ROUNDING) * COORDINATE_ROUNDING;
            var roundedLon = Math.Round(lon / COORDINATE_ROUNDING) * COORDINATE_ROUNDING;
            var cacheKey = $"{roundedLat:F2}_{roundedLon:F2}";

            // Check cache
            lock (_cacheLock)
            {
                if (_weatherCache.TryGetValue(cacheKey, out var cached))
                {
                    var cacheAge = DateTime.UtcNow - cached.Timestamp;
                    if (cacheAge.TotalMinutes < CACHE_DURATION_MINUTES)
                    {
                        _logger.LogDebug("Returning cached weather data for {CacheKey}, age: {Age} minutes", cacheKey, cacheAge.TotalMinutes);
                        return Content(cached.Data, "application/json");
                    }
                    else
                    {
                        // Remove expired cache entry
                        _weatherCache.TryRemove(cacheKey, out _);
                    }
                }
            }

            // OpenWeatherMap Current Weather API
            var url = $"https://api.openweathermap.org/data/2.5/weather?lat={lat}&lon={lon}&units=metric&appid={apiKey}";

            _logger.LogInformation("Fetching weather data from API for coordinates: {Lat}, {Lon}", lat, lon);

            var response = await _httpClient.GetAsync(url);
            var content = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogError("OpenWeatherMap API returned error: {StatusCode}, {Content}", response.StatusCode, content);
                return StatusCode((int)response.StatusCode, new { message = "Error calling OpenWeatherMap API", details = content });
            }

            // Cache the result
            lock (_cacheLock)
            {
                // Limit cache size to prevent memory issues (keep last 100 entries)
                if (_weatherCache.Count >= 100)
                {
                    var oldestKey = _weatherCache.OrderBy(kvp => kvp.Value.Timestamp).First().Key;
                    _weatherCache.TryRemove(oldestKey, out _);
                }
                _weatherCache[cacheKey] = (content, DateTime.UtcNow);
            }

            // Return the JSON response directly
            return Content(content, "application/json");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching weather data");
            return StatusCode(500, new { message = "An error occurred while fetching weather data", error = ex.Message });
        }
    }
}

