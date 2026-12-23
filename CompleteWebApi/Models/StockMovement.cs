namespace ShopApi.Models;

/// <summary>
/// One row of the <c>stock_movements</c> table, plus joined names.
/// Current stock is never stored: it is SUM(IN) - SUM(OUT) over these rows.
/// </summary>
public class StockMovement
{
    public int MovementId { get; set; }
    public int ProductId { get; set; }
    public int RoomId { get; set; }
    public decimal Quantity { get; set; }
    public string Direction { get; set; } = Directions.In;
    public DateTime MovementDate { get; set; }
    public int RecordedByUserId { get; set; }

    /// <summary>Filled by the JOIN in the repository, not a column on stock_movements.</summary>
    public string ProductName { get; set; } = string.Empty;

    /// <summary>Filled by the JOIN in the repository, not a column on stock_movements.</summary>
    public string RoomName { get; set; } = string.Empty;

    /// <summary>Filled by the JOIN in the repository, not a column on stock_movements.</summary>
    public string RecordedByName { get; set; } = string.Empty;
}
