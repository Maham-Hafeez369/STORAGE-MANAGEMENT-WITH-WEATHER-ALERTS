namespace ShopApi.Models;

/// <summary>One row of the <c>sensors</c> table, plus the joined room name.</summary>
public class Sensor
{
    public int SensorId { get; set; }
    public int RoomId { get; set; }
    public string SensorName { get; set; } = string.Empty;
    public string SensorType { get; set; } = string.Empty;
    public string Status { get; set; } = "ACTIVE";
    public DateTime InstalledAt { get; set; }

    /// <summary>Filled by the JOIN in the repository, not a column on sensors.</summary>
    public string RoomName { get; set; } = string.Empty;
}
