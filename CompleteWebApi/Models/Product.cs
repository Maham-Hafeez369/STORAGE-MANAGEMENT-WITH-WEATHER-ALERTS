namespace ShopApi.Models;

/// <summary>
/// One row of the <c>products</c> table. This is the data-layer type; the API
/// should return a DTO instead, so the database shape is not exposed directly.
/// </summary>
public class Product
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string UnitOfMeasure { get; set; } = string.Empty;
    public decimal UnitWeightKg { get; set; }
    public decimal UnitVolumeM3 { get; set; }
    public decimal MinTemperature { get; set; }
    public decimal MaxTemperature { get; set; }
    public decimal MinHumidity { get; set; }
    public decimal MaxHumidity { get; set; }
    public bool IsActive { get; set; }
}
