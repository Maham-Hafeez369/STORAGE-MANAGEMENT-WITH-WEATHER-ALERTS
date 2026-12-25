using System.ComponentModel.DataAnnotations;
namespace CompleteWebApi.Dtos.QueryAndOtherDtos;

/// <summary>Filters for weather readings.</summary>
public class WeatherReadingQueryParameters : PagedQuery
{
    /// <summary>Only this location.</summary>
    public int? LocationId { get; set; }

    /// <summary>OBSERVED or FORECAST.</summary>
    [RegularExpression("^(OBSERVED|FORECAST)$")]
    public string? ReadingType { get; set; }

    /// <summary>Start date and time, inclusive.</summary>
    public DateTime? From { get; set; }

    /// <summary>End date and time, inclusive.</summary>
    public DateTime? To { get; set; }
}
