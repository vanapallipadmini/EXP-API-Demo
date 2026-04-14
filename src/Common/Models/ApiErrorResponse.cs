namespace Common.Models;

public class ApiErrorResponse
{
    public string ErrorCode { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string? Details { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    public string? TraceId { get; set; }

    public static ApiErrorResponse Create(string errorCode, string message, string? details = null, string? traceId = null)
    {
        return new ApiErrorResponse
        {
            ErrorCode = errorCode,
            Message = message,
            Details = details,
            TraceId = traceId,
            Timestamp = DateTime.UtcNow
        };
    }
}
