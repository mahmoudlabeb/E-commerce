namespace Project.Domain.Common;

/// <summary>
/// Standardized API response wrapper used by all endpoints.
/// Ensures a consistent contract between the API and its consumers.
/// </summary>
/// <typeparam name="T">The type of the data payload returned by the endpoint.</typeparam>
public class ApiResponse<T>
{
    // ── Constructors ──────────────────────────────────────────────────────────

    /// <summary>
    /// Private default constructor; use the static factory methods instead.
    /// </summary>
    private ApiResponse() { }

    // ── Properties ────────────────────────────────────────────────────────────

    /// <summary>
    /// HTTP status code mirrored in the response body for client convenience.
    /// </summary>
    public int StatusCode { get; private set; }

    /// <summary>
    /// Indicates whether the operation succeeded.
    /// </summary>
    public bool IsSuccess { get; private set; }

    /// <summary>
    /// A human-readable message describing the outcome.
    /// </summary>
    public string Message { get; private set; } = string.Empty;

    /// <summary>
    /// The actual payload. Null on failure responses.
    /// </summary>
    public T? Data { get; private set; }

    /// <summary>
    /// Collection of validation / business-logic error messages.
    /// Empty on success responses.
    /// </summary>
    public List<string> Errors { get; private set; } = [];

    // ── Static Factory Methods ────────────────────────────────────────────────

    /// <summary>
    /// Creates a successful response.
    /// </summary>
    /// <param name="data">The payload to return.</param>
    /// <param name="message">Optional success message.</param>
    /// <param name="statusCode">HTTP status code (default 200).</param>
    public static ApiResponse<T> Success(T data, string message = "Operation completed successfully.", int statusCode = 200)
        => new()
        {
            StatusCode = statusCode,
            IsSuccess  = true,
            Message    = message,
            Data       = data,
            Errors     = []
        };

    /// <summary>
    /// Creates a 201 Created response.
    /// </summary>
    public static ApiResponse<T> Created(T data, string message = "Resource created successfully.")
        => Success(data, message, 201);

    /// <summary>
    /// Creates a failure response.
    /// </summary>
    /// <param name="message">High-level error message.</param>
    /// <param name="statusCode">HTTP status code (default 400).</param>
    /// <param name="errors">Optional list of granular error details.</param>
    public static ApiResponse<T> Failure(string message, int statusCode = 400, List<string>? errors = null)
        => new()
        {
            StatusCode = statusCode,
            IsSuccess  = false,
            Message    = message,
            Data       = default,
            Errors     = errors ?? []
        };

    /// <summary>
    /// Creates a 401 Unauthorized failure response.
    /// </summary>
    public static ApiResponse<T> Unauthorized(string message = "Unauthorized. Please authenticate.")
        => Failure(message, 401);

    /// <summary>
    /// Creates a 403 Forbidden failure response.
    /// </summary>
    public static ApiResponse<T> Forbidden(string message = "You do not have permission to perform this action.")
        => Failure(message, 403);

    /// <summary>
    /// Creates a 404 Not Found failure response.
    /// </summary>
    public static ApiResponse<T> NotFound(string message = "The requested resource was not found.")
        => Failure(message, 404);

    /// <summary>
    /// Creates a 500 Internal Server Error failure response.
    /// </summary>
    public static ApiResponse<T> ServerError(string message = "An unexpected error occurred on the server.")
        => Failure(message, 500);
}
