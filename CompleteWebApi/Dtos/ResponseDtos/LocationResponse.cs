/// <summary>
/// Represents the location data returned by the backend to the frontend.
/// </summary>
namespace CompleteWebApi.Dtos.ResponseDtos;
public class LocationResponse
{
    /// <summary>
    /// Unique identifier generated automatically by the database.
    /// </summary>
    public int LocationId { get; set; }

    /// <summary>
    /// Name of the city where the storage facility is located.
    /// </summary>
    public string CityName { get; set; } = string.Empty;

    /// <summary>
    /// Country in which the city is located.
    /// </summary>
    public string Country { get; set; } = string.Empty;

    /// <summary>
    /// Geographic latitude, between -90 and 90 degrees.
    /// </summary>
    public decimal Latitude { get; set; }

    /// <summary>
    /// Geographic longitude, between -180 and 180 degrees.
    /// </summary>
    public decimal Longitude { get; set; }

    /// <summary>
    /// Timezone identifier, such as Asia/Karachi.
    /// </summary>
    public string TimeZoneId { get; set; } = string.Empty;

    /// <summary>
    /// ID of the assigned manager.
    /// Null if no manager has been assigned.
    /// </summary>
    public int? ManagerId { get; set; }

    /// <summary>
    /// Indicates whether the location is active.
    /// </summary>
    public bool IsActive { get; set; }

    public string? ProviderPlaceId { get; set; }

    public string? ManagerName { get; set; }
}