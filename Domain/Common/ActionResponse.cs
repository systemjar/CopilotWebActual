using System;

namespace Domain.Common
{
    public class ActionResponse<T>
    {
        public bool IsSuccess { get; set; }
        public string? ErrorMessage { get; set; }
        public List<string>? ErrorDetails { get; set; }
        public T? Result { get; set; }
        public int StatusCode { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;

        // ✅ Nueva propiedad para paginación
        public int TotalCount { get; set; }

        public static ActionResponse<T> Success(T result, int totalCount = 0, int statusCode = 200) => new()
        {
            IsSuccess = true,
            Result = result,
            TotalCount = totalCount,
            StatusCode = statusCode
        };

        public static ActionResponse<T> Failure(string error, int statusCode = 500, List<string>? details = null) => new()
        {
            IsSuccess = false,
            ErrorMessage = error,
            ErrorDetails = details,
            StatusCode = statusCode
        };

        public static ActionResponse<T> FailureFromException(Exception ex, int statusCode = 500) => new()
        {
            IsSuccess = false,
            ErrorMessage = ex.Message,
            ErrorDetails = ex.StackTrace is not null ? new List<string> { ex.StackTrace } : null,
            StatusCode = statusCode
        };
    }
}