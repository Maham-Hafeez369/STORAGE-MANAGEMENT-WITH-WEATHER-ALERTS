namespace CompleteWebApi.Models;

/// <summary>One row of the <c>alert_rules</c> table: a kind of problem that raises an alert.</summary>
public class AlertRule
{
    public int AlertRuleId { get; set; }
    public string RuleName { get; set; } = string.Empty;
    public string ConditionType { get; set; } = string.Empty;
    public string Severity { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}
