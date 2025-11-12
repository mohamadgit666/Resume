 
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
 
public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _logger;

    public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";
        int statusCode = StatusCodes.Status500InternalServerError;
        string message = "Internal Server Error";

        if (exception is Microsoft.EntityFrameworkCore.DbUpdateException dbEx)
        {
            statusCode = StatusCodes.Status500InternalServerError;
            message = "Database operation failed.";
            _logger.LogError(dbEx, "Database exception occurred.");
        }
        else if (exception is UnauthorizedAccessException)
        {
            statusCode = StatusCodes.Status401Unauthorized;
            message = "Unauthorized.";
        }
        else if (exception is TooManyRequestsException)
        {
            statusCode = StatusCodes.Status429TooManyRequests;
            message = "Too many requests. Please try again later.";
        }
        else if (exception is AggregateException aggEx)
        {
            var inner = aggEx.InnerExceptions.FirstOrDefault();
            statusCode = StatusCodes.Status500InternalServerError;
            message = inner?.Message ?? "Multiple errors occurred.";
            _logger.LogError(inner ?? aggEx, "Aggregate exception occurred.");
        }
        else
        {
            _logger.LogError(exception, "Unhandled exception occurred.");
        }

        context.Response.StatusCode = statusCode;

        var problem = new ProblemDetails
        {
            Status = statusCode,
            Title = message,
            Detail = exception.Message,
            Instance = context.TraceIdentifier
        };

        var result = JsonSerializer.Serialize(problem);

        return context.Response.WriteAsync(result);
    }
}

 
public class TooManyRequestsException : Exception
{
    public TooManyRequestsException(string message = "Too many requests") : base(message) { }
}
