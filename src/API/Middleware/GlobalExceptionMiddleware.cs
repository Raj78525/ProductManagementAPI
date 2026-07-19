using System.Text.Json;
using API.Models;
using FluentValidation;

namespace API.Middleware;

public class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;

    public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
            if (context.Response.StatusCode == StatusCodes.Status401Unauthorized && !context.Response.HasStarted)
            {
                await WriteResponseAsync(context, StatusCodes.Status401Unauthorized, "Unauthorized", new List<string>());
            }
            else if (context.Response.StatusCode == StatusCodes.Status403Forbidden && !context.Response.HasStarted)
            {
                await WriteResponseAsync(context, StatusCodes.Status403Forbidden, "Forbidden", new List<string>());
            }
        }
        catch (ValidationException exception)
        {
            await WriteResponseAsync(context, StatusCodes.Status400BadRequest, "Validation failed", exception.Errors.Select(x => x.ErrorMessage).ToList());
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "An unexpected error occurred");
            await WriteResponseAsync(context, StatusCodes.Status500InternalServerError, "An internal server error occurred", new List<string>());
        }
    }

    private static async Task WriteResponseAsync(HttpContext context, int status, string message, ICollection<string> errors)
    {
        context.Response.StatusCode = status;
        context.Response.ContentType = "application/json";
        var response = new ErrorResponse { Status = status, Message = message, Errors = errors };
        await context.Response.WriteAsync(JsonSerializer.Serialize(response));
    }
}
