using System.Net;
using System.Text.Json;
using BookingOderApi.Application.Common;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace BookingOderApi.API.Middleware;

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
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var statusCode = HttpStatusCode.InternalServerError;
        var message = "An unexpected error occurred.";

        switch (exception)
        {
            case ApiException apiException:
                statusCode = (HttpStatusCode)apiException.StatusCode;
                message = apiException.Message;
                break;
            case UnauthorizedAccessException:
                statusCode = HttpStatusCode.Unauthorized;
                message = exception.Message;
                break;
            case KeyNotFoundException:
                statusCode = HttpStatusCode.NotFound;
                message = exception.Message;
                break;
            case DbUpdateException dbUpdateException:
                statusCode = HttpStatusCode.BadRequest;
                message = GetDbUpdateMessage(dbUpdateException);
                _logger.LogWarning(dbUpdateException, "Database update failed.");
                break;
            default:
                _logger.LogError(exception, "Unhandled exception occurred.");
                break;
        }

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)statusCode;

        var response = ApiResponse.Fail(message);

        var json = JsonSerializer.Serialize(response, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        await context.Response.WriteAsync(json);
    }

    private static string GetDbUpdateMessage(DbUpdateException exception)
    {
        var innerMessage = exception.InnerException?.Message ?? exception.Message;

        if (innerMessage.Contains("Data too long", StringComparison.OrdinalIgnoreCase)
            || innerMessage.Contains("too large", StringComparison.OrdinalIgnoreCase))
        {
            return "One or more fields exceed the allowed length. Please reduce the image size or shorten the input.";
        }

        return "Unable to save changes. Please verify the submitted data.";
    }
}
