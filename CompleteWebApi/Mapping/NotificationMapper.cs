using CompleteWebApi.Models;
using CompleteWebApi.Dtos.ResponseDtos;

namespace CompleteWebApi.Mapping;

/// <summary>
/// Converts notification models into response DTOs.
/// </summary>
public static class NotificationMapper
{
    /// <summary>
    /// Maps a Notification model to NotificationResponse.
    /// </summary>
    public static NotificationResponse MapToResponse(Notification notification)
    {
        return new NotificationResponse
        {
            NotificationId = notification.NotificationId,
            LocationId = notification.LocationId,
            CityName = notification.CityName,
            WeatherReadingId = notification.WeatherReadingId,
            EventType = notification.EventType,
            EventScope = notification.EventScope,
            Title = notification.Title,
            Message = notification.Message,
            Severity = notification.Severity,
            IsActive = notification.IsActive,
            CreatedAt = notification.CreatedAt,
            EndedAt = notification.EndedAt
        };
    }
}