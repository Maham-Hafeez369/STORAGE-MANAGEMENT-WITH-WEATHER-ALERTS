using CompleteWebApi.Dtos.WeatherDtos;
using CompleteWebApi.Models;

namespace CompleteWebApi.Mapping;

/// <summary>
/// Converts Open-Meteo API data into application DTOs and models.
/// </summary>
public static class WeatherMapper
{
    /// <summary>
    /// Converts Open-Meteo hourly arrays into individual forecast objects.
    /// </summary>
    public static List<HourlyForecastDto> MapHourlyForecast(
        OpenMeteoHourly hourly)
    {
        var forecasts = new List<HourlyForecastDto>();

        // Each array contains values for the same forecast hours.
        // For example:
        // Time[0] corresponds to Temperature_2m[0],
        // Relative_Humidity_2m[0], and Weather_Code[0].
        //
        // All arrays must have the same number of entries because
        // we use the same index to retrieve their corresponding values.
        if (hourly.Time.Count != hourly.Temperature_2m.Count ||
            hourly.Time.Count != hourly.Relative_Humidity_2m.Count ||
            hourly.Time.Count != hourly.Weather_Code.Count)
        {
            throw new InvalidOperationException(
                "Open-Meteo returned inconsistent hourly forecast data.");
        }

        // We request 25 hourly entries from Open-Meteo:
        // - Index 0 represents the current hour.
        // - Indices 1 to 24 represent the next 24 hours.
        //
        // We start mapping at index 1 to skip the current hour,
        // because current weather is handled separately.
        for (int i = 1; i < hourly.Time.Count; i++)
        {
            // Values at the same index belong to the same forecast hour.
            forecasts.Add(new HourlyForecastDto
            {
                Time = hourly.Time[i],
                Temperature = hourly.Temperature_2m[i],
                Humidity = hourly.Relative_Humidity_2m[i],
                WeatherCode = hourly.Weather_Code[i]
            });
        }

        return forecasts;
    }

    /// <summary>
    /// Converts current weather data into a WeatherReading model
    /// that can be saved in the database.
    /// </summary>
    public static WeatherReading MapCurrentWeather(
        OpenMeteoCurrent current,
        int locationId)
    {
        return new WeatherReading
        {
            // The location for which this weather was retrieved.
            LocationId = locationId,

            // The time at which this weather was observed.
            ApplicableAt = current.Time,

            // The time at which our application retrieved the data.
            FetchedAt = DateTime.UtcNow,

            // Current temperature received from Open-Meteo.
            Temperature = current.Temperature_2m,

            // Current humidity received from Open-Meteo.
            Humidity = current.Relative_Humidity_2m,

            // Open-Meteo weather condition code.
            WeatherCode = current.Weather_Code,

            // This is actual current weather, not forecast weather.
            ReadingType = "OBSERVED"
        };
    }
}