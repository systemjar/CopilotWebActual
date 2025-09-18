using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Common
{
    public class ActionResponse<T>
    {
        public bool IsSuccess { get; set; }
        public string? ErrorMessage { get; set; }
        public List<string>? ErrorDetails { get; set; }
        public T? Result { get; set; }
        public int StatusCode { get; set; }

        public static ActionResponse<T> Success(T result, int statusCode = 200) => new()
        {
            IsSuccess = true,
            Result = result,
            StatusCode = statusCode
        };

        public static ActionResponse<T> Failure(string error, int statusCode = 500, List<string>? details = null) => new()
        {
            IsSuccess = false,
            ErrorMessage = error,
            ErrorDetails = details,
            StatusCode = statusCode
        };
    }
}