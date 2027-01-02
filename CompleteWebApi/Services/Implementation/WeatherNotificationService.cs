
using CompleteWebApi.Services.Interfaces;
using CompleteWebApi.Models;
using CompleteWebApi.Dtos.WeatherDtos;
using CompleteWebApi.Repository.Interfaces;
using CompleteWebApi.Enums;
using CompleteWebApi.Dtos.ResponseDtos;
using CompleteWebApi.Mapping;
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

            // Check whether at least one forecast hour triggers this event.
            bool isForecastTriggered = forecasts.Any(forecast =>
                checker.IsTriggered(
                    forecast.Temperature,
                    forecast.WeatherCode));

            // -------------------------------------------------
            // FORECAST NOTIFICATION
            // -------------------------------------------------

            // Prepare the forecast notification.
            // This object is created whether the event is triggered or not.
            var forecastNotification = new Notification
            {
                LocationId = location.LocationId,

                // Forecast data is kept in memory, not saved in the database.
                WeatherReadingId = null,

                EventType = checker.EventType.ToString(),
                EventScope = "FORECAST",

                Title = $"Upcoming {checker.EventType} Alert",

                // Generate a message according to the forecast event type.
                Message = checker.EventType switch
                {
                    WeatherEventType.ExtremeHeat =>
                        "Extreme heat is expected within the next 24 hours.",

                    WeatherEventType.ExtremeCold =>
                        "Extreme cold is expected within the next 24 hours.",

                    WeatherEventType.Storm =>
                        "Thunderstorm is expected within the next 24 hours.",

                    _ => "A weather event is expected within the next 24 hours."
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

                    _ => NotificationSeverity.INFO.ToString()
                },

                IsActive = true
            };

            // Manage the forecast notification using the common method.
            await ManageNotificationAsync(
                forecastNotification,
                isForecastTriggered,
                ct);

            // -------------------------------------------------
            // CURRENT NOTIFICATION
            // -------------------------------------------------

            // Prepare the current notification.
            // This object is created whether the event is triggered or not.
            var currentNotification = new Notification
            {
                LocationId = location.LocationId,

                // Current notifications reference the saved weather reading.
                WeatherReadingId = currentReading.WeatherReadingId,

                EventType = checker.EventType.ToString(),
                EventScope = "CURRENT",

                Title = $"{checker.EventType} Alert",

                // Generate a message according to the current weather event.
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

                    _ => NotificationSeverity.INFO.ToString()
                },

                IsActive = true
            };

            // Manage the current notification using the common method.
            await ManageNotificationAsync(
                currentNotification,
                isTriggered,
                ct);
        }
    }

    /// <summary>
    /// Creates, retains, or deactivates a notification
    /// according to whether the weather event is triggered.
    /// </summary>
    private async Task ManageNotificationAsync(
        Notification notification,
        bool isTriggered,
        CancellationToken ct)
    {
        // Find an active notification for this location,
        // event type, and scope.
        var existingNotification =
            await _notificationRepository.GetActiveAsync(
                notification.LocationId,
                notification.EventType,
                notification.EventScope,
                ct);

        if (isTriggered)
        {
            if (existingNotification == null)
            {
                // CASE 1:
                // Event is triggered and no active notification exists.
                // Create a new notification.
                await _notificationRepository.CreateAsync(
                    notification,
                    ct);
            }
            else
            {
                // CASE 2:
                // Event is triggered and an active notification exists.
                // Keep the existing notification.
                // Do not create a duplicate.
            }
        }
        else
        {
            if (existingNotification != null)
            {
                // CASE 3:
                // Event is no longer triggered, but an active notification exists.
                // Deactivate it and record its ending time.
                await _notificationRepository.DeactivateAsync(
                    existingNotification.NotificationId,
                    ct);
            }
            else
            {
                // CASE 4:
                // Event is not triggered and no active notification exists.
                // Nothing needs to be done.
            }
        }
    }


        /// <summary>
    /// Retrieves all currently active weather notifications.
    /// </summary>
    /// <summary>

    public async Task<IEnumerable<NotificationResponse>> GetAllActiveAsync(
        CancellationToken ct = default)
    {
        // Retrieve all active notifications from the repository.
        var notifications = await _notificationRepository.GetAllActiveAsync(ct);

        // Convert notification models into response DTOs.
        return notifications.Select(NotificationMapper.MapToResponse);
    }
}
