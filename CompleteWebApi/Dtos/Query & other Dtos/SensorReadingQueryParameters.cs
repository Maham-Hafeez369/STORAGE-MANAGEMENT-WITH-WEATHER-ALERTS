/// <summary>Filters for reading history.</summary>
public class SensorReadingQueryParameters : PagedQuery
{
    /// <summary>Only this sensor.</summary>
    public int? SensorId { get; set; }

    /// <summary>Start date and time, inclusive.</summary>
    public DateTime? From { get; set; }

    /// <summary>End date and time, inclusive.</summary>
    public DateTime? To { get; set; }
}
