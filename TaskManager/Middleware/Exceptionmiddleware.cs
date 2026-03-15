using Domain.Exceptions;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Text.Json;

namespace TaskManager.Middleware
{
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
                // FluentValidation pipeline failures → 400
                var errors = ex.Errors
                    .GroupBy(e => e.PropertyName)
                    .ToDictionary(
                        g => g.Key,
                        g => g.Select(e => e.ErrorMessage).ToArray());

                await WriteResponse(context, HttpStatusCode.BadRequest, new
                {
                    type = "ValidationError",
                    title = "One or more validation errors occurred.",
                    status = 400,
                    errors
                });
            }
            catch (DomainException ex)
            {
                // Business rule violations → 422
                _logger.LogWarning("Domain exception: {Message}", ex.Message);

                await WriteResponse(context, HttpStatusCode.UnprocessableEntity, new
                {
                    type = "DomainError",
                    title = ex.Message,
                    status = 422
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                _logger.LogWarning("Unauthorized: {Message}", ex.Message);

                await WriteResponse(context, HttpStatusCode.Forbidden, new
                {
                    type = "Forbidden",
                    title = "You do not have permission to perform this action.",
                    status = 403
                });
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning("Not found: {Message}", ex.Message);

                await WriteResponse(context, HttpStatusCode.NotFound, new
                {
                    type = "NotFound",
                    title = ex.Message,
                    status = 404
                });
            }
            catch (Exception ex)
            {
                // Catch-all → 500, never leak stack trace to client
                _logger.LogError(ex, "Unhandled exception: {Message}", ex.Message);

                await WriteResponse(context, HttpStatusCode.InternalServerError, new
                {
                    type = "ServerError",
                    title = "An unexpected error occurred. Please try again later.",
                    status = 500
                });
            }
        }

        private static async Task WriteResponse(HttpContext context, HttpStatusCode statusCode, object body)
        {
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)statusCode;

            var json = JsonSerializer.Serialize(body, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            await context.Response.WriteAsync(json);
        }
    }

    // Extension method for clean registration in Program.cs
    public static class ExceptionMiddlewareExtensions
    {
        public static IApplicationBuilder UseExceptionMiddleware(this IApplicationBuilder app)
            => app.UseMiddleware<ExceptionMiddleware>();
    }
}