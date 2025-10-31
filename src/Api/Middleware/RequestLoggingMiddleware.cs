using System;

namespace Api.Middleware;

public class RequestLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestLoggingMiddleware> _logger;

    public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    // public async Task InvokeAsync(HttpContext context)
    // {
    //     _logger.LogInformation("Incoming {Method} {Path}", context.Request.Method, context.Request.Path);

    //     try
    //     {
    //         // Log request
    //         _logger.LogInformation("Incoming Request: {method} {url}", context.Request.Method, context.Request.Path);

    //         var originalBodyStream = context.Response.Body;
    //         using var responseBody = new MemoryStream();
    //         context.Response.Body = responseBody;

    //         await _next(context); // Continue the pipeline

    //         // Log response
    //         context.Response.Body.Seek(0, SeekOrigin.Begin);
    //         var responseText = await new StreamReader(context.Response.Body).ReadToEndAsync();
    //         context.Response.Body.Seek(0, SeekOrigin.Begin);

    //         _logger.LogInformation("Response {statusCode}: {response}", context.Response.StatusCode, responseText);

    //         await responseBody.CopyToAsync(originalBodyStream);
    //     }
    //     finally
    //     {
    //         _logger.LogInformation("Completed {Method} {Path} with status {StatusCode}",
    //             context.Request.Method, context.Request.Path, context.Response.StatusCode);
    //     }
    // }
}
