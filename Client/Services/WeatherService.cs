using System.Net.Http.Json;
using Shared.Models;

namespace Client.Services;

public interface IWeatherService
{
    Task<WeatherForecast[]?> GetWeatherForecastAsync(bool forceRefresh = false);
    Task<WeatherForecast?> GetWeatherForecastByIdAsync(int id, bool forceRefresh = false);
    void ClearCache();
}

public class WeatherService : IWeatherService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<WeatherService> _logger;
    
    // Cache to prevent redundant API calls
    private WeatherForecast[]? _cachedForecasts;
    private DateTime? _lastFetchTime;
    private readonly TimeSpan _cacheExpiry = TimeSpan.FromMinutes(10); // Weather data cached for 10 minutes
    
    // Prevent multiple simultaneous calls
    private Task<WeatherForecast[]?>? _ongoingForecastRequest;

    public WeatherService(HttpClient httpClient, ILogger<WeatherService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<WeatherForecast[]?> GetWeatherForecastAsync(bool forceRefresh = false)
    {
        // Return cached data if valid and not forced refresh
        if (!forceRefresh && IsCacheValid())
        {
            _logger.LogInformation("Returning cached weather forecasts ({ForecastCount} items)", _cachedForecasts?.Length ?? 0);
            return _cachedForecasts;
        }

        // Prevent duplicate simultaneous calls
        if (_ongoingForecastRequest != null)
        {
            _logger.LogInformation("Waiting for ongoing weather forecast request to complete");
            return await _ongoingForecastRequest;
        }

        try
        {
            _logger.LogInformation("Fetching weather forecasts from API (forceRefresh: {ForceRefresh})", forceRefresh);
            
            _ongoingForecastRequest = FetchWeatherFromApi();
            var forecasts = await _ongoingForecastRequest;

            // Update cache
            if (forecasts != null)
            {
                _cachedForecasts = forecasts;
                _lastFetchTime = DateTime.Now;
                _logger.LogInformation("Weather forecasts cached successfully ({ForecastCount} items)", forecasts.Length);
            }

            return forecasts;
        }
        finally
        {
            _ongoingForecastRequest = null;
        }
    }

    public async Task<WeatherForecast?> GetWeatherForecastByIdAsync(int id, bool forceRefresh = false)
    {
        // Try to get from cached forecasts first
        if (!forceRefresh && IsCacheValid() && _cachedForecasts != null)
        {
            if (id >= 0 && id < _cachedForecasts.Length)
            {
                var cachedForecast = _cachedForecasts[id];
                _logger.LogInformation("Returning cached weather forecast with ID {ForecastId}", id);
                return cachedForecast;
            }
        }

        try
        {
            _logger.LogInformation("Fetching weather forecast {ForecastId} from API", id);
            return await _httpClient.GetFromJsonAsync<WeatherForecast>($"api/weather/{id}");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while fetching weather forecast {ForecastId}", id);
            return null;
        }
    }

    public void ClearCache()
    {
        _logger.LogInformation("Clearing weather forecast cache");
        _cachedForecasts = null;
        _lastFetchTime = null;
    }

    private bool IsCacheValid()
    {
        return _cachedForecasts != null && 
               _lastFetchTime.HasValue && 
               DateTime.Now - _lastFetchTime.Value < _cacheExpiry;
    }

    private async Task<WeatherForecast[]?> FetchWeatherFromApi()
    {
        try
        {
            var forecasts = await _httpClient.GetFromJsonAsync<WeatherForecast[]>("api/weather");
            
            if (forecasts != null && forecasts.Length > 0)
            {
                _logger.LogInformation("Successfully fetched {ForecastCount} weather forecasts from API", forecasts.Length);
                return forecasts;
            }
            else
            {
                _logger.LogWarning("API returned empty or null weather forecast list");
                return Array.Empty<WeatherForecast>();
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while fetching weather forecasts");
            throw;
        }
    }
}