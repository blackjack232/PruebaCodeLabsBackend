namespace EventManagement.Application.Results;

using System.Net;

public record OperationResult<T>
{
    public required bool Success { get; init; }

    public required string Message { get; init; }

    public required HttpStatusCode StatusCode { get; init; }

    public IEnumerable<string> Errors { get; init; } = [];

    public T? Data { get; init; }

    public static OperationResult<T> SuccessResult(T data, string message = "Operation completed successfully.", HttpStatusCode statusCode = HttpStatusCode.OK)
    {
        return new OperationResult<T>
        {
            Success = true,
            Message = message,
            StatusCode = statusCode,
            Data = data,
            Errors = []
        };
    }

    public static OperationResult<T> FailureResult(string message, HttpStatusCode statusCode = HttpStatusCode.BadRequest, IEnumerable<string>? errors = null)
    {
        return new OperationResult<T>
        {
            Success = false,
            Message = message,
            StatusCode = statusCode,
            Data = default,
            Errors = errors ?? []
        };
    }

    public static OperationResult<T> CreatedResult(T data, string message = "Resource created successfully.")
    {
        return new OperationResult<T>
        {
            Success = true,
            Message = message,
            StatusCode = HttpStatusCode.Created,
            Data = data,
            Errors = []
        };
    }

    public static OperationResult<T> NotFoundResult(string message = "Resource not found.")
    {
        return new OperationResult<T>
        {
            Success = false,
            Message = message,
            StatusCode = HttpStatusCode.NotFound,
            Data = default,
            Errors = []
        };
    }

    public static OperationResult<T> UnauthorizedResult(string message = "Unauthorized access.")
    {
        return new OperationResult<T>
        {
            Success = false,
            Message = message,
            StatusCode = HttpStatusCode.Unauthorized,
            Data = default,
            Errors = []
        };
    }

    public static OperationResult<T> ForbiddenResult(string message = "Access forbidden.")
    {
        return new OperationResult<T>
        {
            Success = false,
            Message = message,
            StatusCode = HttpStatusCode.Forbidden,
            Data = default,
            Errors = []
        };
    }

    public static OperationResult<T> ConflictResult(string message = "Resource conflict.", IEnumerable<string>? errors = null)
    {
        return new OperationResult<T>
        {
            Success = false,
            Message = message,
            StatusCode = HttpStatusCode.Conflict,
            Data = default,
            Errors = errors ?? []
        };
    }

    public static OperationResult<T> UnprocessableEntityResult(string message = "Validation failed.", IEnumerable<string>? errors = null)
    {
        return new OperationResult<T>
        {
            Success = false,
            Message = message,
            StatusCode = HttpStatusCode.UnprocessableEntity,
            Data = default,
            Errors = errors ?? []
        };
    }
}
