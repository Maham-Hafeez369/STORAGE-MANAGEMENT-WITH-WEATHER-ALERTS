namespace CompleteWebApi.Exceptions;

/// <summary>
/// Exception thrown when a requested resource cannot be found.
/// </summary>
public class NotFoundException : AppException
{
    public NotFoundException(string message)
        : base(404, "Not Found", message)
    {
    }
}