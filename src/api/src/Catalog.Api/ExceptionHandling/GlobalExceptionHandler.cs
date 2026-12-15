using Catalog.Domain.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Catalog.Api.ExceptionHandling;

public class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext ctx, Exception ex, CancellationToken ct)
    {
        var (status, title) = ex switch
        {
            NotFoundException => (404, "Not found"),
            DuplicateReferenceException => (409, "Duplicate reference"),
            InsufficientStockException => (409, "Insufficient stock"),
            ConcurrencyConflictException => (409, "Concurrency conflict"),
            DomainValidationException => (400, "Validation failed"),
            _ => (500, "An unexpected error occurred")
        };

        if (status == 500) logger.LogError(ex, "Unhandled exception");
        else logger.LogWarning("Business rule violation: {Message}", ex.Message);

        var problem = new ProblemDetails
        {
            Status = status,
            Title = title,
            Detail = status == 500 ? null : ex.Message
        };

        if (ex is DomainValidationException v)
            problem.Extensions["errors"] = new Dictionary<string, string[]> { [v.Field] = [v.Message] };

        ctx.Response.StatusCode = status;
        await ctx.Response.WriteAsJsonAsync(problem, ct);
        return true;
    }
}