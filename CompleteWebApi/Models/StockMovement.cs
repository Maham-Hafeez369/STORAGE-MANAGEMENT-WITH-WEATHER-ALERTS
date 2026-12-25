namespace CompleteWebApi.Models;

/// <summary>One row of the <c>stock_movements</c> table: stock going into or out of a room.</summary>
public class StockMovement
{
    public int MovementId { get; set; }
    public int ProductId { get; set; }
    public int RoomId { get; set; }
    public decimal Quantity { get; set; }
    public string Direction { get; set; } = string.Empty;
    public DateTime MovementDate { get; set; }
    public int RecordedByUserId { get; set; }

    // Filled by a JOIN in the repository, not columns on this table.
    public string ProductName { get; set; } = string.Empty;
    public string RoomName { get; set; } = string.Empty;
    public string RecordedByName { get; set; } = string.Empty;
}
