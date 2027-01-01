
using System.Text.Json.Serialization;

namespace CompleteWebApi.Dtos.WeatherDtos;

/// <summary>
/// Main response received from the Open-Meteo weather API.
/// </summary>
public class OpenMeteoResponse
{
    // Maps the JSON "current" section to this C# property.
    [JsonPropertyName("current")]
    public OpenMeteoCurrent Current { get; set; } = new();

    // Maps the JSON "hourly" section to this C# property.
    [JsonPropertyName("hourly")]
    public OpenMeteoHourly Hourly { get; set; } = new();
}

/// <summary>
/// Current weather conditions for a location.
/// </summary>
public class OpenMeteoCurrent
{
    // Maps the JSON "time" field.
    [JsonPropertyName("time")]
    public DateTime Time { get; set; }

    // Maps the JSON "temperature_2m" field.
    [JsonPropertyName("temperature_2m")]
    public decimal Temperature_2m { get; set; }

    // Maps the JSON "relative_humidity_2m" field.
    [JsonPropertyName("relative_humidity_2m")]
    public decimal Relative_Humidity_2m { get; set; }

    // Maps the JSON "weather_code" field.
    [JsonPropertyName("weather_code")]
    public int Weather_Code { get; set; }
}

/// <summary>
/// Hourly forecast data for the requested forecast period.
/// </summary>
public class OpenMeteoHourly
{
    // Maps the JSON "time" array.
    [JsonPropertyName("time")]
    public List<DateTime> Time { get; set; } = new();

    // Maps the JSON "temperature_2m" array.
    [JsonPropertyName("temperature_2m")]
    public List<decimal> Temperature_2m { get; set; } = new();

    // Maps the JSON "relative_humidity_2m" array.
    [JsonPropertyName("relative_humidity_2m")]
    public List<decimal> Relative_Humidity_2m { get; set; } = new();

    // Maps the JSON "weather_code" array.
    [JsonPropertyName("weather_code")]
    public List<int> Weather_Code { get; set; } = new();
}
