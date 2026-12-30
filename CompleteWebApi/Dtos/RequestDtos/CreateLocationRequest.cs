using System.ComponentModel.DataAnnotations;
namespace CompleteWebApi.Dtos.RequestDtos;

/// <summary>
/// Data received from the frontend when creating a location.
/// </summary>
public class CreateLocationRequest
{
    /// <summary>
    /// City name. Required, maximum 100 characters.
    /// </summary>
    
    [Required]
    [StringLength(100)]
    public string CityName { get; set; } = string.Empty;

    /// <summary>
    /// Country name. Required, maximum 100 characters.
    /// </summary>
    
    [Required]
    [StringLength(100)]
    public string Country { get; set; } = string.Empty;

    /// <summary>
    /// Geographic latitude. Required, between -90 and 90 degrees.
    /// </summary>

    [Required]
    [Range(typeof(decimal), "-90", "90")]
    public decimal? Latitude { get; set; }

    /// <summary>
    /// Geographic longitude. Required, between -180 and 180 degrees.
    /// </summary>

    [Required]
    [Range(typeof(decimal), "-180", "180")]
    public decimal? Longitude { get; set; }

    /// <summary>
    /// Timezone identifier. Required, maximum 64 characters.
    /// </summary>
 
    [Required]
    [StringLength(64)]
    public string TimeZoneId { get; set; } = string.Empty;

/// <summary>
/// Optional Google or other provider place identifier.
/// </summary>
[StringLength(100)]
public string? ProviderPlaceId { get; set; }

/// <summary>
/// Optional ID of the manager assigned to this location.
/// </summary>
[Range(1, int.MaxValue)]
public int? ManagerId { get; set; }


}