namespace ShopApi.Models;

/// <summary>One row of the <c>storage_rooms</c> table, plus the joined city name.</summary>
public class StorageRoom
{
    public int RoomId { get; set; }
    public int LocationId { get; set; }
    public string RoomName { get; set; } = string.Empty;
    public decimal CapacityKg { get; set; }
    public decimal CapacityM3 { get; set; }
    public string OperationalStatus { get; set; } = RoomStatuses.Operational;
    public bool IsActive { get; set; }

    /// <summary>Filled by the JOIN in the repository, not a column on storage_rooms.</summary>
    public string CityName { get; set; } = string.Empty;
}
