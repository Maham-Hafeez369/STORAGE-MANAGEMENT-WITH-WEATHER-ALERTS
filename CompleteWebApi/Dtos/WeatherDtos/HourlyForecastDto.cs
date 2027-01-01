namespace CompleteWebApi.Dtos.WeatherDtos;

/// <summary>
/// Represents weather forecast information for one particular hour.
/// Created by mapping data from the Open-Meteo hourly response.
/// </summary>
public class HourlyForecastDto
{
    // The hour for which this forecast applies.
    public DateTime Time { get; set; }

    // Forecast temperature in Celsius.
    public decimal Temperature { get; set; }

    // Forecast relative humidity percentage.
    public decimal Humidity { get; set; }

    // Open-Meteo weather condition code.
    public int WeatherCode { get; set; }
}