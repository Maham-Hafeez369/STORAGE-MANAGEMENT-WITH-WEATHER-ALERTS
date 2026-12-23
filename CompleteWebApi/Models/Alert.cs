namespace ShopApi.Models;

/// <summary>
/// One row of the <c>alerts</c> table, plus joined display fields.
/// The table also has a generated column <c>active_key</c> that only MySQL uses
/// (to block duplicate unresolved alerts); it has no property here and Dapper
/// simply ignores columns without a matching property.
/// </summary>
public class Alert
{
    public int AlertId { get; set; }
    public int RoomId { get; set; }
    public int RequirementId { get; set; }
    public int AlertRuleId { get; set; }
    public int SensorReadingId { get; set; }
    public string Severity { get; set; } = string.Empty;
    public DateTime RaisedAt { get; set; }
    public string CurrentState { get; set; } = AlertStates.Open;
    public DateTime? ResolvedAt { get; set; }
    public int? ResolvedByUserId { get; set; }

    /// <summary>Filled by the JOIN in the repository, not a column on alerts.</summary>
    public string RoomName { get; set; } = string.Empty;

    /// <summary>Filled by the JOIN in the repository, not a column on alerts.</summary>
    public string? RuleName { get; set; }
}
