using CompleteWebApi.Dtos.WeatherDtos;

namespace CompleteWebApi.Services.Interfaces;

/// <summary>
/// Defines operations for retrieving weather information
/// from the external Open-Meteo API.
/// </summary>
public interface IWeatherService
{
    /// <summary>
    /// Retrieves current weather and mapped hourly forecast
    /// for a location using its coordinates and timezone.
    /// </summary>
    Task<WeatherDataDto> GetWeatherAsync(
        double latitude,
        double longitude,
        string timeZoneId,
        CancellationToken cancellationToken = default);
}