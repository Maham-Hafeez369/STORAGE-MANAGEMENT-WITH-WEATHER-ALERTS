
namespace CompleteWebApi.Models;

/// <summary>
/// One row of the <c>notifications</c> table:
/// a weather notification associated with a location.
/// </summary>
public class Notification
{
    public int NotificationId { get; set; }

    public int LocationId { get; set; }

    // Nullable because forecast notifications do not reference a saved weather reading.
    public int? WeatherReadingId { get; set; }

    // Identifies the weather event, such as ExtremeHeat or HighHumidity.
    public string EventType { get; set; } = string.Empty;

    // Identifies whether the event is CURRENT or FORECAST.
    public string EventScope { get; set; } = string.Empty;

    public string Title { get; set; } = string.Empty;

    public string Message { get; set; } = string.Empty;

    public string Severity { get; set; } = string.Empty;

    // Indicates whether the weather condition is still active or expected.
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; }

    // Set when the weather event is no longer active.
    public DateTime? EndedAt { get; set; }

    // Filled by a JOIN in the repository, not a column on this table.
    public string CityName { get; set; } = string.Empty;
}
