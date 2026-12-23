namespace ShopApi.Models;

/// <summary>
/// One row of the <c>room_requirements</c> table. A room keeps a history of its
/// limits; the current version is the row whose EffectiveTo is null.
/// </summary>
public class RoomRequirement
{
    public int RequirementId { get; set; }
    public int RoomId { get; set; }
    public decimal MinTemperature { get; set; }
    public decimal MaxTemperature { get; set; }
    public decimal MinHumidity { get; set; }
    public decimal MaxHumidity { get; set; }
    public DateTime EffectiveFrom { get; set; }
    public DateTime? EffectiveTo { get; set; }
}
