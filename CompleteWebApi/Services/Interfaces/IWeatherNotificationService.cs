using CompleteWebApi.Models;
using CompleteWebApi.Dtos.WeatherDtos;

namespace CompleteWebApi.Services.Interfaces;

/// <summary>
/// Defines operations for processing weather conditions
/// and managing their notifications.
/// </summary>
public interface IWeatherNotificationService
{
    /// <summary>
    /// Processes current weather and hourly forecasts
    /// to detect and manage weather notifications.
    /// </summary>
    Task ProcessWeatherAsync(
        Location location,
        WeatherReading currentReading,
        IReadOnlyCollection<HourlyForecastDto> forecasts,
        CancellationToken ct = default);
}