namespace ShopApi.Models;

/// <summary>One row of the <c>sensor_readings</c> table.</summary>
public class SensorReading
{
    public int SensorReadingId { get; set; }
    public int SensorId { get; set; }
    public decimal Temperature { get; set; }
    public decimal Humidity { get; set; }
    public DateTime MeasuredAt { get; set; }
}
