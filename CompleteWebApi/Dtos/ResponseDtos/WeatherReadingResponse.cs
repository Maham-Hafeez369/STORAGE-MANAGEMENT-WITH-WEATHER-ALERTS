namespace CompleteWebApi.Dtos.ResponseDtos;

/// <summary>
/// Current weather reading information returned to the frontend.
/// </summary>
public class WeatherReadingResponse
{
    public int WeatherReadingId { get; set; }

    public int LocationId { get; set; }

    public string CityName { get; set; } = string.Empty;

    public DateTime ApplicableAt { get; set; }

    public DateTime FetchedAt { get; set; }

    public decimal Temperature { get; set; }

    public decimal Humidity { get; set; }

    // Open-Meteo weather condition code.
    public int? WeatherCode { get; set; }

    public string ReadingType { get; set; } = string.Empty;
}