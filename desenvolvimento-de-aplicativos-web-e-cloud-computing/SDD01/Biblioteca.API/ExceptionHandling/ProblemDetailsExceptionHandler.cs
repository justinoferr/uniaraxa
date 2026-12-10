using Biblioteca.Application.Exceptions;
using Biblioteca.Domain.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Biblioteca.API.ExceptionHandling;

public class ProblemDetailsExceptionHandler(IProblemDetailsService problemDetailsService) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        var statusCode = exception switch
        {
            DomainValidationException => StatusCodes.Status400BadRequest,
            BookNotFoundException => StatusCodes.Status404NotFound,
            DuplicateBookException => StatusCodes.Status409Conflict,
            _ => 0
        };
        if (statusCode == 0)
        {
            return false;
        }

        httpContext.Response.StatusCode = statusCode;
        return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            ProblemDetails = new ProblemDetails { Status = statusCode, Detail = exception.Message }
        });
    }
}
