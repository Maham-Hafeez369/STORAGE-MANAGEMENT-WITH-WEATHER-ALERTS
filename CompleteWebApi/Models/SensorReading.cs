namespace CompleteWebApi.Models;

/// <summary>One row of the <c>sensor_readings</c> table: one measurement taken by a sensor.</summary>
public class SensorReading
{
    public int SensorReadingId { get; set; }
    public int SensorId { get; set; }
    public decimal? Temperature { get; set; }
    public decimal? Humidity { get; set; }
    public DateTime MeasuredAt { get; set; }

    // Filled by a JOIN in the repository, not columns on this table.
    public string SensorName { get; set; } = string.Empty;
}
