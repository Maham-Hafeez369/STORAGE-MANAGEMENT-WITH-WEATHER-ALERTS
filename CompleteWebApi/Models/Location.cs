namespace CompleteWebApi.Models;
/// <summary>One row of the <c>locations</c> table: a city site that contains storage rooms.</summary>
public class Location
{
    public int LocationId { get; set; }
    public string CityName { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }
    public string TimeZoneId { get; set; } = string.Empty;
    public string? ProviderPlaceId { get; set; }
    public int? ManagerId { get; set; }
    public bool IsActive { get; set; }

    // Filled by a JOIN in the repository, not columns on this table.
    public string? ManagerName { get; set; }
}
