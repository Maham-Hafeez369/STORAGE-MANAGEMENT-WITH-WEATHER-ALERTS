namespace CompleteWebApi.Dtos.WeatherDtos;

/// <summary>
/// Contains current weather and mapped hourly forecast data
/// ready for the application to process.
/// </summary>
public class WeatherDataDto
{
    // Current weather received from Open-Meteo.
    public OpenMeteoCurrent Current { get; set; } = new();

    // The next 24 hours of forecast, mapped into individual objects.
    public List<HourlyForecastDto> Forecasts { get; set; } = new();
}