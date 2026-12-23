namespace ShopApi.Models;

/// <summary>One row of the <c>notifications</c> table, plus the joined city name.</summary>
public class Notification
{
    public int NotificationId { get; set; }
    public int LocationId { get; set; }
    public int WeatherReadingId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string Severity { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }

    /// <summary>Null means the notification never expires.</summary>
    public DateTime? ExpiresAt { get; set; }

    /// <summary>Filled by the JOIN in the repository, not a column on notifications.</summary>
    public string CityName { get; set; } = string.Empty;
}
