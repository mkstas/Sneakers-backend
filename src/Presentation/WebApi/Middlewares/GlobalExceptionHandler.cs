using Domain.Exceptions;
using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;

namespace WebApi.Middlewares;

/// <summary>
/// Handles exceptions and writes an error response.
/// </summary>
internal sealed class GlobalExceptionHandler : IExceptionHandler
{
    private sealed record ErrorResponse(
        int Status,
        object[] Errors);

    /// <summary>Maps an exception.</summary>
    /// <param name="httpContext">Current HTTP context.</param>
    /// <param name="exception">Exception to process.</param>
    /// <returns><see langword="true"/> to indicate the exception was handled.</returns>
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        ErrorResponse response = exception switch
        {
            ValidationException ex => new ErrorResponse(
                StatusCodes.Status400BadRequest,
                [.. ex.Errors.Select(e => new { field = e.PropertyName, message = e.ErrorMessage })]),

            BadRequestException ex => new ErrorResponse(StatusCodes.Status400BadRequest, [ex.Message]),
            NotFoundException ex => new ErrorResponse(StatusCodes.Status404NotFound, [ex.Message]),
            ConflictException ex => new ErrorResponse(StatusCodes.Status409Conflict, [ex.Message]),
            BadHttpRequestException => new ErrorResponse(StatusCodes.Status400BadRequest, ["Invalid request format."]),
            _ => new ErrorResponse(StatusCodes.Status500InternalServerError, ["Something went wrong."])
        };

        httpContext.Response.StatusCode = response.Status;
        await httpContext.Response.WriteAsJsonAsync(response, cancellationToken);

        return true;
    }
}
