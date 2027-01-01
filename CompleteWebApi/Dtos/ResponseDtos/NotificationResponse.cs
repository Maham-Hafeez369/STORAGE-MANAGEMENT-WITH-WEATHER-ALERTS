
namespace CompleteWebApi.Dtos.ResponseDtos;

/// <summary>
/// Notification information returned to the frontend.
/// </summary>
public class NotificationResponse
{
    public int NotificationId { get; set; }

    public int LocationId { get; set; }

    public string CityName { get; set; } = string.Empty;

    public int? WeatherReadingId { get; set; }

    public string EventType { get; set; } = string.Empty;

    public string EventScope { get; set; } = string.Empty;

    public string Title { get; set; } = string.Empty;

    public string Message { get; set; } = string.Empty;

    public string Severity { get; set; } = string.Empty;

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? EndedAt { get; set; }
}
