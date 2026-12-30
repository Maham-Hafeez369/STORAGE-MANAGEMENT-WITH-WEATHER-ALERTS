namespace CompleteWebApi.Exceptions;

/// <summary>
/// Represents an error when the client sends an invalid request.
/// </summary>
public class BadRequestException : Exception
{
    public BadRequestException(string message)
        : base(message)
    {
    }
}