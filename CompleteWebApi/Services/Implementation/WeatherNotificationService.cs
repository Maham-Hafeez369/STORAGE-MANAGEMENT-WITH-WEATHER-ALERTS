
using CompleteWebApi.Services.Interfaces;
using CompleteWebApi.Models;
using CompleteWebApi.Dtos.WeatherDtos;
using CompleteWebApi.Repository.Interfaces;
using CompleteWebApi.Enums;

namespace CompleteWebApi.Services.Implementation;


/// <summary>
/// Coordinates weather event checkers and manages
/// weather notifications.
/// </summary>
public class WeatherNotificationService : IWeatherNotificationService
{
    // Stores all registered weather event checkers.
    private readonly IEnumerable<IWeatherEventChecker> _eventCheckers;

    // Handles database operations for weather notifications.
    private readonly INotificationRepository _notificationRepository;

    public WeatherNotificationService(
        IEnumerable<IWeatherEventChecker> eventCheckers,
        INotificationRepository notificationRepository)
    {
        // Store all registered event checker objects.
        _eventCheckers = eventCheckers;

        // Store the notification repository.
        _notificationRepository = notificationRepository;
    }

    /// <summary>
    /// Processes current weather and hourly forecasts
    /// to detect weather events.
    /// </summary>
    public async Task ProcessWeatherAsync(
        Location location,
        WeatherReading currentReading,
        IReadOnlyCollection<HourlyForecastDto> forecasts,
        CancellationToken ct = default)
    {
        // Check each registered event checker against current weather.
        foreach (var checker in _eventCheckers)
        {
            // Each checker checks its own weather condition.
            // For example:
            // ExtremeHeatEventChecker checks temperature > 40°C.
            // ExtremeColdEventChecker checks temperature < 5°C.
            // StormEventChecker checks WMO weather codes 95, 96, 99.
            bool isTriggered = checker.IsTriggered(
                currentReading.Temperature,
                currentReading.WeatherCode ?? 0);

                
            Console.WriteLine(
            $"Location: {location.CityName} | " +
            $"Event: {checker.EventType} | " +
            $"Triggered: {isTriggered} | " +
            $"Temperature: {currentReading.Temperature}°C | " +
            $"Weather Code: {currentReading.WeatherCode}");  

            // Check whether an active CURRENT notification
            // already exists for this location and event type.
            var existingNotification =
                await _notificationRepository.GetActiveAsync(
                    location.LocationId,
                    checker.EventType.ToString(),
                    "CURRENT",
                    ct);

            if (isTriggered)
            {
                // The weather condition is currently occurring.

                if (existingNotification != null)
                {
                    // An active notification already exists.
                    // We do not need to create another one.
                }
                else
                {
                    // No active notification exists.
                    // Create a new notification for this event.

                    var notification = new Notification
                    {
                        LocationId = location.LocationId,

                        // Current notifications reference the saved
                        // weather reading that triggered the event.
                        WeatherReadingId = currentReading.WeatherReadingId,

                        // Convert the enum event type into a string
                        // because the database column stores VARCHAR.
                        EventType = checker.EventType.ToString(),

                        EventScope = "CURRENT",

                        Title = $"{checker.EventType} Alert",

                        // Generate a message according to the detected current weather event.
                         Message = checker.EventType switch
                            {
                                WeatherEventType.ExtremeHeat =>
                                    $"Extreme heat detected. Current temperature is {currentReading.Temperature}°C.",

                                WeatherEventType.ExtremeCold =>
                                    $"Extreme cold detected. Current temperature is {currentReading.Temperature}°C.",

                                WeatherEventType.Storm =>
                                    "Thunderstorm detected at this location.",

                                _ => "A weather event has been detected."
                            },

                        // Select severity according to the event type.
                        Severity = checker.EventType switch
                        {
                            WeatherEventType.ExtremeHeat =>
                                NotificationSeverity.CRITICAL.ToString(),

                            WeatherEventType.ExtremeCold =>
                                NotificationSeverity.WARNING.ToString(),

                            WeatherEventType.Storm =>
                                NotificationSeverity.CRITICAL.ToString(),

                            // Default severity if a new event type
                            // is introduced without a specific mapping.
                            _ => NotificationSeverity.INFO.ToString()
                        },

                        IsActive = true
                    };

                    await _notificationRepository.CreateAsync(
                        notification,
                        ct);
                }
            }
            else
            {
                // The weather condition is no longer occurring.

                if (existingNotification != null)
                {
                    // An active notification exists, but its condition
                    // is no longer triggered.
                    // Deactivate it and record its ending time.
                    await _notificationRepository.DeactivateAsync(
                        existingNotification.NotificationId,
                        ct);
                }

                // If no active notification exists, nothing needs to be done.
            }
        }
    }
}
