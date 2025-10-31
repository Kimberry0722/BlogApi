using System;

namespace SharedKernel;

public class ApiResponse<T>
{
    public int StatusCode { get; set; }
    public string? Error { get; set; }
    public string? Message { get; set; }
    public T? Data { get; set; }
    public IDictionary<string, string[]>? Details { get; set; }
}


public static class ApiResponse
{
    public static ApiResponse<T> Success<T>(T? data, int statusCode = 200, string? message = null)
    {
        return new ApiResponse<T>
        {
            StatusCode = statusCode,
            Message = message ?? "Request successful.",
            Data = data
        };
    }

    public static ApiResponse<object> Fail(string error, int statusCode = 500, string? message = null, IDictionary<string, string[]>? details = null)
    {
        return new ApiResponse<object>
        {
            StatusCode = statusCode,
            Error = error,
            Message = message,
            Details = details
        };
    }
}
