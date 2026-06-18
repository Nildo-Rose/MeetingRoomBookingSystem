using System.Net;
using System.Text.Json;
using RoomBooking.Application.Common;

namespace RoomBooking.Api.Middleware;

// Catches exceptions from controllers/services and returns consistent JSON errors
public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;   // Next middleware in the pipeline
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);  // Pass request to controllers
        }
        catch (AppValidationException ex)
        {
            _logger.LogWarning(ex, "Validation failed for {Path}", context.Request.Path);
            await WriteProblemDetailsAsync(context, HttpStatusCode.BadRequest, "Validation failed", ex.Errors);
        }
        catch (NotFoundException ex)
        {
            _logger.LogWarning(ex, "Resource not found for {Path}", context.Request.Path);
            await WriteProblemDetailsAsync(context, HttpStatusCode.NotFound, ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception for {Path}", context.Request.Path);
            await WriteProblemDetailsAsync(context, HttpStatusCode.InternalServerError, "An unexpected error occurred.");
        }
    }

    // Writes RFC 7807-style problem JSON that the Vue client can parse
    private static async Task WriteProblemDetailsAsync(
        HttpContext context,
        HttpStatusCode statusCode,
        string title,
        object? errors = null)
    {
        context.Response.ContentType = "application/problem+json";
        context.Response.StatusCode = (int)statusCode;

        var problem = new Dictionary<string, object?>
        {
            ["title"] = title,
            ["status"] = (int)statusCode
        };

        if (errors is not null)
        {
            problem["errors"] = errors;  // Field-level validation messages
        }

        await context.Response.WriteAsync(JsonSerializer.Serialize(problem));
    }
}
