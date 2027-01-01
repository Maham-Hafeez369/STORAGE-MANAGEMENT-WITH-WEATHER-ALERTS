using CompleteWebApi.Enums;
using CompleteWebApi.Services.Interfaces;

namespace CompleteWebApi.Services.Implementation.WeatherEvents;

/// <summary>
/// Checks whether the weather condition indicates a storm.
/// </summary>
public class StormEventChecker : IWeatherEventChecker
{
    // Identifies the event handled by this checker.
    public WeatherEventType EventType => WeatherEventType.Storm;

    /// <summary>
    /// Returns true when the weather code indicates a thunderstorm.
    /// </summary>
    public bool IsTriggered(decimal temperature, int weatherCode)
    {
        // WMO codes 95, 96, and 99 represent thunderstorm conditions.
        return weatherCode is 95 or 96 or 99;
    }
}