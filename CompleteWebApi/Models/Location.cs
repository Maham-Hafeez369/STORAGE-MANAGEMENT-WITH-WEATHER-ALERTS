namespace ShopApi.Models;

/// <summary>One row of the <c>locations</c> table, plus the joined manager name.</summary>
public class Location
{
    public int LocationId { get; set; }
    public string CityName { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }
    public string TimeZoneId { get; set; } = string.Empty;
    public string? ProviderPlaceId { get; set; }
    public int? ManagerUserId { get; set; }
    public bool IsActive { get; set; }

    /// <summary>Filled by the JOIN in the repository, not a column on locations.</summary>
    public string? ManagerName { get; set; }
}
