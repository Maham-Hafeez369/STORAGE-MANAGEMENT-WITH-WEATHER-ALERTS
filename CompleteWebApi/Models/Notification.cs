namespace CompleteWebApi.Models;

/// <summary>One row of the <c>notifications</c> table: a weather message for a location.</summary>
public class Notification
{
    public int NotificationId { get; set; }
    public int LocationId { get; set; }
    public int WeatherReadingId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string Severity { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime? ExpiresAt { get; set; }

    // Filled by a JOIN in the repository, not columns on this table.
    public string CityName { get; set; } = string.Empty;
}
