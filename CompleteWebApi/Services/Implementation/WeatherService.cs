using System.Net.Http.Json;
using CompleteWebApi.Dtos.WeatherDtos;
using CompleteWebApi.Services.Interfaces;
using CompleteWebApi.Mapping;

namespace CompleteWebApi.Services.Implementation;

/// <summary>
/// Communicates with the Open-Meteo API to retrieve weather information.
/// </summary>
public class WeatherService : IWeatherService
{
    // Stores the HttpClient instance provided by dependency injection.
    private readonly HttpClient _httpClient;

    // Constructor injection: .NET provides the HttpClient instance.
    public WeatherService(HttpClient httpClient)
    {
        _httpClient = httpClient;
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
            $"https://api.open-meteo.com/v1/forecast" +
            $"?latitude={latitude}" +
            $"&longitude={longitude}" +
            $"&current=temperature_2m,relative_humidity_2m,weather_code" +
            $"&hourly=temperature_2m,relative_humidity_2m,weather_code" +
            $"&forecast_hours=25" +
            $"&timezone={Uri.EscapeDataString(timeZoneId)}";

        // Send an HTTP GET request to Open-Meteo.
        using HttpResponseMessage response = await _httpClient.GetAsync(
            url,
            cancellationToken);

        // Throw an exception if the API returns an unsuccessful HTTP status.
        response.EnsureSuccessStatusCode();

        // Read the JSON response and convert it into our C# DTO object.
        OpenMeteoResponse? weatherData =
            await response.Content.ReadFromJsonAsync<OpenMeteoResponse>(
                cancellationToken: cancellationToken);

        // Handle an empty response body.
        if (weatherData == null)
        {
            throw new InvalidOperationException(
                "Open-Meteo returned an empty weather response.");
        }

        // Convert the hourly arrays into individual forecast objects.
        List<HourlyForecastDto> forecasts =
            WeatherMapper.MapHourlyForecast(weatherData.Hourly);

        // Combine current weather and mapped forecast into one DTO.
        return new WeatherDataDto
        {
            Current = weatherData.Current,
            Forecasts = forecasts
        };
    }
}