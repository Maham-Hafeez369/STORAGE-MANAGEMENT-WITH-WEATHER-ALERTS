using CompleteWebApi.Models;

namespace CompleteWebApi.Repository.Interfaces;

/// <summary>
/// Defines database operations for weather readings.
/// </summary>
public interface IWeatherReadingRepository
{
    /// <summary>
    /// Saves a current weather reading in the database.
    /// </summary>
    Task<WeatherReading> CreateAsync(
        WeatherReading reading,
        CancellationToken ct = default);
}