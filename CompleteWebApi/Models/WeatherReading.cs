namespace ShopApi.Models;

/// <summary>One row of the <c>weather_readings</c> table.</summary>
public class WeatherReading
{
    public int WeatherReadingId { get; set; }
    public int LocationId { get; set; }

    /// <summary>The time the reading is FOR (past for observed, future for forecast).</summary>
    public DateTime ApplicableAt { get; set; }

    /// <summary>The time we downloaded it from the weather provider.</summary>
    public DateTime FetchedAt { get; set; }

    public decimal Temperature { get; set; }
    public decimal Humidity { get; set; }
    public string ReadingType { get; set; } = WeatherTypes.Observed;
}
