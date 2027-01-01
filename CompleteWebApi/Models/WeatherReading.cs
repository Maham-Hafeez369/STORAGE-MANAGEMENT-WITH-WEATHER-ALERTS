namespace CompleteWebApi.Models;

/// <summary>
/// One row of the <c>weather_readings</c> table:
/// observed or forecast weather for a location.
/// </summary>
public class WeatherReading
{
    public int WeatherReadingId { get; set; }

    public int LocationId { get; set; }

    public DateTime ApplicableAt { get; set; }

    public DateTime FetchedAt { get; set; }

    public decimal Temperature { get; set; }

    public decimal Humidity { get; set; }

    // Open-Meteo weather condition code. Nullable if unavailable.
    public int? WeatherCode { get; set; }

    public string ReadingType { get; set; } = string.Empty;

    // Filled by a JOIN in the repository, not a column on this table.
    public string CityName { get; set; } = string.Empty;
}
