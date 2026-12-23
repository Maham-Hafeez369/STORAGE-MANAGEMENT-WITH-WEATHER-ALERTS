namespace ShopApi.Models;

/// <summary>One row of the <c>alert_rules</c> table.</summary>
public class AlertRule
{
    public int AlertRuleId { get; set; }
    public string? RuleName { get; set; }
    public string ConditionType { get; set; } = string.Empty;
    public string Severity { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}
