namespace CompleteWebApi.Exceptions;

/// <summary>
/// Exception thrown when authentication fails.
/// </summary>
public class UnauthorizedException : AppException
{
    public UnauthorizedException(string message)
        : base(401, "Unauthorized", message)
    {
    }
}