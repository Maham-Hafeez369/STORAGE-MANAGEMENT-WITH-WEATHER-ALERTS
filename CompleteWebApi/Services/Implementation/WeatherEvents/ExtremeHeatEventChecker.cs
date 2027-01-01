using CompleteWebApi.Enums;
using CompleteWebApi.Services.Interfaces;

namespace CompleteWebApi.Services.Implementation.WeatherEvents;

/// <summary>
/// Checks whether the current or forecast weather
/// meets the extreme heat condition.
/// </summary>
public class ExtremeHeatEventChecker : IWeatherEventChecker
{
    // Identifies the event handled by this checker.
    public WeatherEventType EventType => WeatherEventType.ExtremeHeat;

    /// <summary>
    /// Returns true when the temperature exceeds 40°C.
    /// </summary>
    public bool IsTriggered(decimal temperature, int weatherCode)
    {
        return temperature > 40;
    }
}