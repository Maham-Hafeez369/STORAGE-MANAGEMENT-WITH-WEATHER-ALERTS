namespace CompleteWebApi.Exceptions;

/// <summary>
/// Exception thrown when an operation conflicts with existing data.
/// </summary>
public class ConflictException : AppException
{
    public ConflictException(string message)
        : base(409, "Conflict", message)
    {
    }
}