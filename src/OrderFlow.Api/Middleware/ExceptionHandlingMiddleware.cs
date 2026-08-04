using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FluentValidation;
using Npgsql;
using OrderFlow.Domain.Exceptions;
using System.Text.Json;

namespace OrderFlow.Api.Middleware;

/// <summary>
/// Maps domain, validation and persistence failures to a consistent ProblemDetails response.
/// </summary>
public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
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
            await _next(context);
        }
        catch (Exception ex)
        {
            var (statusCode, title) = ex switch
            {
                KeyNotFoundException => (StatusCodes.Status404NotFound, "Resource not found"),
                DbUpdateConcurrencyException => (StatusCodes.Status409Conflict, "Concurrent modification conflict"),
                DbUpdateException { InnerException: PostgresException postgres }
                    when postgres.SqlState == PostgresErrorCodes.UniqueViolation
                    => (StatusCodes.Status409Conflict, "Unique constraint conflict"),
                DbUpdateException => (StatusCodes.Status409Conflict, "Database constraint conflict"),
                InsufficientStockException => (StatusCodes.Status409Conflict, "Insufficient stock"),
                InvalidOrderStatusTransitionException => (StatusCodes.Status409Conflict, "Invalid order status transition"),
                BusinessRuleException => (StatusCodes.Status409Conflict, "Operation cannot be completed"),
                ValidationException => (StatusCodes.Status400BadRequest, "Validation failed"),
                ArgumentException => (StatusCodes.Status400BadRequest, "Invalid request"),
                DomainException => (StatusCodes.Status400BadRequest, "Business rule violation"),
                UnauthorizedAccessException => (StatusCodes.Status403Forbidden, "Forbidden"),
                _ => (StatusCodes.Status500InternalServerError, "Unexpected error")
            };

            if (statusCode == StatusCodes.Status500InternalServerError)
                _logger.LogError(ex, "Unhandled exception, correlation id {CorrelationId}", context.TraceIdentifier);
            else
                _logger.LogWarning(ex, "Handled exception mapped to {StatusCode}", statusCode);

            var problem = new ProblemDetails
            {
                Status = statusCode,
                Title = title,
                Detail = statusCode == StatusCodes.Status500InternalServerError
                    ? "An unexpected error occurred. Use the correlation id when checking server logs."
                    : ex.Message,
                Instance = context.Request.Path,
                Extensions = { ["correlationId"] = context.TraceIdentifier }
            };

            if (ex is ValidationException validationException)
            {
                problem.Extensions["errors"] = validationException.Errors
                    .GroupBy(e => e.PropertyName)
                    .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray());
            }

            context.Response.ContentType = "application/problem+json";
            context.Response.StatusCode = statusCode;
            await context.Response.WriteAsync(JsonSerializer.Serialize(problem), context.RequestAborted);
        }
    }
}
