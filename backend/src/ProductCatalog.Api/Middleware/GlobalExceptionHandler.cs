using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using ProductCatalog.Application.Exceptions;
using ProductCatalog.Domain.Exceptions;

namespace ProductCatalog.Api.Middleware;

public sealed class GlobalExceptionHandler(
    ILogger<GlobalExceptionHandler> logger,
    IHostEnvironment environment) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        if (exception is NotFoundException notFound)
        {
            await WriteProblemAsync(
                httpContext,
                StatusCodes.Status404NotFound,
                "Not found",
                notFound.Message,
                cancellationToken);
            return true;
        }

        if (exception is DomainException domain)
        {
            await WriteProblemAsync(
                httpContext,
                StatusCodes.Status400BadRequest,
                "Bad request",
                domain.Message,
                cancellationToken);
            return true;
        }

        logger.LogError(exception, "Unhandled exception");

        var detail = environment.IsDevelopment()
            ? exception.Message
            : "An unexpected error occurred.";

        await WriteProblemAsync(
            httpContext,
            StatusCodes.Status500InternalServerError,
            "Server error",
            detail,
            cancellationToken);
        return true;
    }

    private static Task WriteProblemAsync(
        HttpContext httpContext,
        int status,
        string title,
        string detail,
        CancellationToken cancellationToken)
    {
        httpContext.Response.StatusCode = status;
        return httpContext.Response.WriteAsJsonAsync(
            new ProblemDetails
            {
                Title = title,
                Detail = detail,
                Status = status,
            },
            cancellationToken);
    }
}
