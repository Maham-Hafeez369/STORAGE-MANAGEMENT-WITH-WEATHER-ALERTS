using System.ComponentModel.DataAnnotations;

/// <summary>Update an alert rule. The condition type is fixed.</summary>
namespace CompleteWebApi.Dtos.UpdateDtos;
public class UpdateAlertRuleRequest
{
    /// <summary>Unique rule name.</summary>
    [Required]
    [StringLength(100)]
    public string RuleName { get; set; } = string.Empty;

    /// <summary>INFO, WARNING or CRITICAL.</summary>
    [Required]
    [RegularExpression("^(INFO|WARNING|CRITICAL)$")]
    public string Severity { get; set; } = string.Empty;
}
