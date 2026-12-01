namespace Qaryati.Application.Exceptions;

public enum ErrorType
{
    Validation,
    NotFound,
    Conflict,
    Unauthorized,
    Forbidden
}

public sealed class AppException : Exception
{
    public ErrorType ErrorType { get; }

    public AppException(ErrorType errorType, string message)
        : base(message)
    {
        ErrorType = errorType;
    }
}
