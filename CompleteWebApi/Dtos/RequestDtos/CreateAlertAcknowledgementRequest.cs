using System.ComponentModel.DataAnnotations;
namespace CompleteWebApi.Dtos.RequestDtos;

/// <summary>
/// Data received when creating an alert acknowledgement.
/// </summary>
public class CreateAlertAcknowledgementRequest
{
    /// <summary>
    /// ID of the alert being acknowledged. Required.
    /// </summary>
    [Required]
    [Range(1, int.MaxValue)]
    public int? AlertId { get; set; }

    /// <summary>
    /// Optional note, maximum 500 characters.
    /// </summary>
    [StringLength(500)]
    public string? Note { get; set; }
}
