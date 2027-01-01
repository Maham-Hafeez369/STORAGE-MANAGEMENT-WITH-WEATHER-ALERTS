using CompleteWebApi.Enums;
using CompleteWebApi.Services.Interfaces;

namespace CompleteWebApi.Services.Implementation.WeatherEvents;

/// <summary>
/// Checks whether the current or forecast weather
/// meets the extreme cold condition.
/// </summary>
public class ExtremeColdEventChecker : IWeatherEventChecker
{
    // Identifies the event handled by this checker.
    public WeatherEventType EventType => WeatherEventType.ExtremeCold;

    /// <summary>
    /// Returns true when the temperature falls below 5°C.
    /// </summary>
    public bool IsTriggered(decimal temperature, int weatherCode)
    {
        return temperature < 5;
    }
}