using Domain.Exceptions;
using FluentValidation;
using System.Net;
using System.Text.Json;

namespace TaskManager.API.Middleware;

public class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;
    private readonly IWebHostEnvironment _env;

    public GlobalExceptionMiddleware(
        RequestDelegate next,
        ILogger<GlobalExceptionMiddleware> logger,
        IWebHostEnvironment env)
    {
        _next = next;
        _logger = logger;
        _env = env;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (ValidationException ex)
        {
            // FluentValidation errors → 422 Unprocessable Entity
            _logger.LogWarning(
                "Validation failed: {Errors}",
                string.Join(", ", ex.Errors
                    .Select(e => e.ErrorMessage)));

            context.Response.StatusCode = 422;
            context.Response.ContentType = "application/json";

            var errors = ex.Errors
                .GroupBy(e => e.PropertyName)
                .ToDictionary(
                    g => g.Key,
                    g => g.Select(e => e.ErrorMessage).ToArray()
                );

            await context.Response.WriteAsync(
                JsonSerializer.Serialize(new
                {
                    error = "Validation failed",
                    errorCode = "VALIDATION_ERROR",
                    errors
                },
                new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                }));
        }
        catch (DomainException ex)
        {
            // Business rule violations → 400 Bad Request
            _logger.LogWarning(
                "Domain error [{Code}]: {Message}",
                ex.Code, ex.Message);

            context.Response.StatusCode = 400;
            context.Response.ContentType = "application/json";

            await context.Response.WriteAsync(
                JsonSerializer.Serialize(new
                {
                    error = ex.Message,
                    errorCode = ex.Code
                },
                new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                }));
        }
        catch (UnauthorizedAccessException ex)
        {
            // Manual auth checks → 401
            _logger.LogWarning("Unauthorized: {Message}", ex.Message);

            context.Response.StatusCode = 401;
            context.Response.ContentType = "application/json";

            await context.Response.WriteAsync(
                JsonSerializer.Serialize(new
                {
                    error = "Unauthorized",
                    errorCode = "AUTH_UNAUTHORIZED"
                },
                new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                }));
        }
        catch (Exception ex)
        {
            // Everything else → 500
            _logger.LogError(ex,
                "Unhandled exception on {Method} {Path}",
                context.Request.Method,
                context.Request.Path);

            context.Response.StatusCode = 500;
            context.Response.ContentType = "application/json";

            // Don't expose internal details in production
            var message = _env.IsDevelopment()
                ? ex.Message
                : "An unexpected error occurred";

            await context.Response.WriteAsync(
                JsonSerializer.Serialize(new
                {
                    error = message,
                    errorCode = "SERVER_ERROR"
                },
                new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                }));
        }
    }
}