namespace CompleteWebApi.Exceptions;

/// <summary>
/// Base class for application-specific exceptions.
/// Stores the HTTP status code and title associated with an error.
/// </summary>
public class AppException : Exception
{
    // HTTP status code to return to the client.
    public int StatusCode { get; }

    // Short description of the error.
    public string Title { get; }

    // Constructor receives the details of the application error.
    public AppException(int statusCode, string title, string message)
        : base(message)
    {
        StatusCode = statusCode;
        Title = title;
    }
}