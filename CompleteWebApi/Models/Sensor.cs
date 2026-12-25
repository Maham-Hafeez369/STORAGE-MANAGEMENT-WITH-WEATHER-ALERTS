namespace CompleteWebApi.Models;

/// <summary>One row of the <c>sensors</c> table: a measuring device installed in a room.</summary>
public class Sensor
{
    public int SensorId { get; set; }
    public int RoomId { get; set; }
    public string SensorName { get; set; } = string.Empty;
    public string SensorType { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime InstalledAt { get; set; }

    // Filled by a JOIN in the repository, not columns on this table.
    public string RoomName { get; set; } = string.Empty;
}
