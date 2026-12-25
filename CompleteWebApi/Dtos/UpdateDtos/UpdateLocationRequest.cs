using System.ComponentModel.DataAnnotations;
namespace CompleteWebApi.Dtos.UpdateDtos;

/// <summary>Update a location.</summary>
public class UpdateLocationRequest
{
    /// <summary>City name.</summary>
    [Required]
    [StringLength(100)]
    public string CityName { get; set; } = string.Empty;

    /// <summary>Country name.</summary>
    [Required]
    [StringLength(100)]
    public string Country { get; set; } = string.Empty;

    /// <summary>Latitude.</summary>
    [Required]
    [Range(typeof(decimal), "-90", "90")]
    public decimal? Latitude { get; set; }

    /// <summary>Longitude.</summary>
    [Required]
    [Range(typeof(decimal), "-180", "180")]
    public decimal? Longitude { get; set; }

    /// <summary>Time zone ID.</summary>
    [Required]
    [StringLength(64)]
    public string TimeZoneId { get; set; } = string.Empty;
}
