using CompleteWebApi.Enums;

namespace CompleteWebApi.Services.Interfaces;

/// <summary>
/// Defines a common contract for checking individual weather events.
/// </summary>
public interface IWeatherEventChecker
{
    // Identifies the weather event handled by this checker.
    WeatherEventType EventType { get; }

    // Checks whether the supplied weather conditions trigger this event.
    bool IsTriggered(decimal temperature, int weatherCode);
}