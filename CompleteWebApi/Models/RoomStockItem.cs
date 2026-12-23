namespace ShopApi.Models;

/// <summary>
/// NOT a table. One row of the result set returned by the stored procedure
/// <c>sp_room_stock</c>; Dapper fills it from the procedure's output.
/// </summary>
public class RoomStockItem
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string UnitOfMeasure { get; set; } = string.Empty;
    public decimal CurrentQuantity { get; set; }
    public decimal OccupiedKg { get; set; }
    public decimal OccupiedM3 { get; set; }
}
