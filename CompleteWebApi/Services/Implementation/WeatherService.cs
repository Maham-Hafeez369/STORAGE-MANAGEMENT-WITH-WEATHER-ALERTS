
using System.Net.Http.Json;
using CompleteWebApi.Dtos.WeatherDtos;
using CompleteWebApi.Services.Interfaces;
using CompleteWebApi.Mapping;
using CompleteWebApi.Exceptions;

namespace CompleteWebApi.Services.Implementation;

/// <summary>
/// Communicates with the Open-Meteo API to retrieve weather information.
/// </summary>
public class WeatherService : IWeatherService
{
    // Stores the HttpClient instance provided by dependency injection.
    private readonly HttpClient _httpClient;
    private readonly string _baseUrl;

    
    // Constructor injection: .NET provides the HttpClient and configuration.
    public WeatherService(
        HttpClient httpClient,
        IConfiguration configuration)
    {
        _httpClient = httpClient;

        // Read the Open-Meteo base URL from appsettings.json.
        _baseUrl = configuration["WeatherApi:BaseUrl"]
            ?? throw new InvalidOperationException(
                "Weather API BaseUrl is not configured.");
    }
    

    /// <summary>
    /// Retrieves current weather and hourly forecast for a location.
    /// </summary>
    public async Task<WeatherDataDto> GetWeatherAsync(
        double latitude,
        double longitude,
        string timeZoneId,
        CancellationToken cancellationToken = default)
    {
        // Build the Open-Meteo API URL using the location coordinates.
        string url =
            $"{_baseUrl}" +
            $"?latitude={latitude}" +
            $"&longitude={longitude}" +
            $"&current=temperature_2m,relative_humidity_2m,weather_code" +
            $"&hourly=temperature_2m,relative_humidity_2m,weather_code" +
            $"&forecast_hours=25" +
            $"&timezone={Uri.EscapeDataString(timeZoneId)}";

        // Send an HTTP GET request to Open-Meteo.
        HttpResponseMessage response;

        try
        {
            response = await _httpClient.GetAsync(url, cancellationToken);
        }
        catch (OperationCanceledException)
            when (!cancellationToken.IsCancellationRequested)
        {
            // The HTTP request timed out.
            throw new ExternalApiException(
                "Open-Meteo request timed out.",
                503);
        }
        catch (HttpRequestException)
        {
            // A network or connection failure occurred.
            throw new ExternalApiException(
                "Unable to communicate with Open-Meteo.",
                503);
        }

        using (response)
        {
            // Throw an exception if the API returns an unsuccessful HTTP status.
            if (!response.IsSuccessStatusCode)
            {
                throw new ExternalApiException(
                    $"Open-Meteo returned HTTP status {(int)response.StatusCode}.");
            }

            // Read the JSON response and convert it into our C# DTO object.

            OpenMeteoResponse? weatherData;

            try
            {
                weatherData = await response.Content.ReadFromJsonAsync<OpenMeteoResponse>(
                    cancellationToken: cancellationToken);
            }
            catch (System.Text.Json.JsonException)
            {
                // Open-Meteo returned JSON that could not be converted into our DTO.
                throw new ExternalApiException(
                    "Open-Meteo returned an invalid JSON response.");
            }

            // Handle an empty response body.
            if (weatherData == null)
            {
                throw new ExternalApiException(
                    "Open-Meteo returned an empty weather response.");
            }

            // Convert the hourly arrays into individual forecast objects.

            List<HourlyForecastDto> forecasts;

            try
            {
                forecasts = WeatherMapper.MapHourlyForecast(weatherData.Hourly);
            }
            catch (InvalidOperationException)
            {
                // Open-Meteo returned inconsistent hourly forecast data.
                throw new ExternalApiException(
                    "Open-Meteo returned inconsistent hourly forecast data.");
            }

            // Combine current weather and mapped forecast into one DTO.
            return new WeatherDataDto
            {
                Current = weatherData.Current,
                Forecasts = forecasts
            };
        }
    }
}
