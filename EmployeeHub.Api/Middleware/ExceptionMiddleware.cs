using System.Net;
using System.Text.Json;
using FluentValidation;

namespace EmployeeHub.Api.Middleware;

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
        catch (ValidationException ex)
        {
            _logger.LogWarning(ex, "Validation exception");
            await WriteResponseAsync(context, HttpStatusCode.BadRequest, ex.Errors.Select(e => e.ErrorMessage));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception");
            await WriteResponseAsync(context, HttpStatusCode.InternalServerError, new[] { "An unexpected error occurred." });
        }
    }

    private static async Task WriteResponseAsync(HttpContext context, HttpStatusCode statusCode, IEnumerable<string> errors)
    {
        context.Response.StatusCode = (int)statusCode;
        context.Response.ContentType = "application/json";

        var payload = new
        {
            success = false,
            message = statusCode == HttpStatusCode.BadRequest ? "Validation failed" : "Request failed",
            errors
        };

        await context.Response.WriteAsync(JsonSerializer.Serialize(payload));
    }
}
