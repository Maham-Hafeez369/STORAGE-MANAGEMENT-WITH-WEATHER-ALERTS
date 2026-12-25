using System.ComponentModel.DataAnnotations;
namespace CompleteWebApi.Dtos.RequestDtos;

/// <summary>
/// Data received when creating an alert rule.
/// </summary>
public class CreateAlertRuleRequest
{
    /// <summary>
    /// Rule name. Required, maximum 100 characters, unique.
    /// </summary>
    [Required]
    [StringLength(100)]
    public string RuleName { get; set; } = string.Empty;

    /// <summary>
    /// Required: TEMP_ABOVE_MAX, TEMP_BELOW_MIN, HUMIDITY_ABOVE_MAX or HUMIDITY_BELOW_MIN.
    /// </summary>
    [Required]
    [RegularExpression("^(TEMP_ABOVE_MAX|TEMP_BELOW_MIN|HUMIDITY_ABOVE_MAX|HUMIDITY_BELOW_MIN)$")]
    public string ConditionType { get; set; } = string.Empty;

    /// <summary>
    /// Required: INFO, WARNING or CRITICAL.
    /// </summary>
    [Required]
    [RegularExpression("^(INFO|WARNING|CRITICAL)$")]
    public string Severity { get; set; } = string.Empty;
}
