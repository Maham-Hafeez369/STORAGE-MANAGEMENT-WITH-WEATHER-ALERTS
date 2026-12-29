namespace CompleteWebApi.Models;

/// <summary>One row of the <c>alert_acknowledgements</c> table: a record that a user has seen an alert.</summary>
public class AlertAcknowledgement
{
    public int AcknowledgementId { get; set; }
    public int AlertId { get; set; }
    public int UserId { get; set; }
    public DateTime AcknowledgedAt { get; set; }
    public string? Note { get; set; }

    // Filled by a JOIN in the repository, not columns on this table.
    public string UserName { get; set; } = string.Empty;
}
