namespace CompleteWebApi.Models;

/// <summary>One row of the <c>storage_rooms</c> table: a cold room inside a location.</summary>
public class StorageRoom
{
    public int RoomId { get; set; }
    public int LocationId { get; set; }
    public string RoomName { get; set; } = string.Empty;
    public decimal CapacityKg { get; set; }
    public decimal CapacityM3 { get; set; }
    public decimal OccupiedKg { get; set; }
    public decimal OccupiedM3 { get; set; }
    public string OperationalStatus { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public int? OperatorId { get; set; }

    // Filled by a JOIN in the repository, not columns on this table.
    public string CityName { get; set; } = string.Empty;
    public string? OperatorName { get; set; }
}
