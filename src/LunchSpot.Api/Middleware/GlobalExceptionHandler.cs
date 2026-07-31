using System.Net;
using LunchSpot.Core.DTOs.Common;
using LunchSpot.Core.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using ValidationException = LunchSpot.Core.Exceptions.ValidationException;

namespace LunchSpot.Api.Middleware;

public class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
  public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
  {
    (HttpStatusCode statusCode, ApiResponseDto<object> response) = MapException(exception);

    logger.LogError(exception, "Unhandled exception on {Method} {Path}: {Message}",
      httpContext.Request.Method, httpContext.Request.Path, exception.Message);

    httpContext.Response.StatusCode = (int)statusCode;
    httpContext.Response.ContentType = "application/json";

    await httpContext.Response.WriteAsJsonAsync(response, cancellationToken);

    return true;
  }

  private static (HttpStatusCode StatusCode, ApiResponseDto<object> Response) MapException(Exception exception)
  {
    return exception switch
    {
      NotFoundException notFoundException => (
        HttpStatusCode.NotFound,
        ApiResponseDto<object>.ErrorResult(notFoundException.Message)),

      ValidationException validationException => (
        HttpStatusCode.BadRequest,
        ApiResponseDto<object>.ErrorResult(validationException.Message, validationException.Errors)),

      UnauthorizedAccessException unauthorizedAccessException => (
        HttpStatusCode.Unauthorized,
        ApiResponseDto<object>.ErrorResult(unauthorizedAccessException.Message)),

      _ => (
        HttpStatusCode.InternalServerError,
        ApiResponseDto<object>.ErrorResult("An unexpected error occurred. Please try again later."))
    };
  }
}
