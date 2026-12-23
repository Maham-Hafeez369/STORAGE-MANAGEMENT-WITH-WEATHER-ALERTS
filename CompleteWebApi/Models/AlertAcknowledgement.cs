namespace ShopApi.Models;

/// <summary>
/// One row of the <c>alert_acknowledgements</c> table, plus the joined user name.
/// One alert has at most one acknowledgement.
/// </summary>
public class AlertAcknowledgement
{
    public int AcknowledgementId { get; set; }
    public int AlertId { get; set; }
    public int UserId { get; set; }
    public DateTime AcknowledgedAt { get; set; }
    public string? Note { get; set; }

    /// <summary>Filled by the JOIN in the repository, not a column on alert_acknowledgements.</summary>
    public string UserName { get; set; } = string.Empty;
}
