namespace CompleteWebApi.Models;

/// <summary>One row of the <c>operator</c> table: a user who works as a room operator.</summary>
public class Operator
{
    public int OperatorId { get; set; }

    // Filled by a JOIN in the repository, not columns on this table.
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}
