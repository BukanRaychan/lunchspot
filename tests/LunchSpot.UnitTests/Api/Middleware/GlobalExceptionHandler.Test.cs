using System.Text.Json;
using LunchSpot.Api.Middleware;
using LunchSpot.Core.DTOs.Common;
using LunchSpot.Core.Exceptions;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using NSubstitute;
using NUnit.Framework;

namespace LunchSpot.UnitTests.Api.Middleware;

[TestFixture]
public class GlobalExceptionHandlerTest
{
  private ILogger<GlobalExceptionHandler> _logger = null!;
  private GlobalExceptionHandler _sut = null!;
  private static JsonSerializerOptions _jsonOptions = null!;

  [SetUp]
  public void SetUp()
  {
    _logger = Substitute.For<ILogger<GlobalExceptionHandler>>();
    _sut = new GlobalExceptionHandler(_logger);
    _jsonOptions = new JsonSerializerOptions
    {
      PropertyNameCaseInsensitive = true
    };
  }

  private static DefaultHttpContext CreateHttpContext()
  {
    return new DefaultHttpContext
    {
      Response = { Body = new MemoryStream() }
    };
  }

  private static async Task<ApiResponseDto<object>> ReadResponseBodyAsync(HttpContext httpContext)
  {
    httpContext.Response.Body.Seek(0, SeekOrigin.Begin);
    using StreamReader reader = new(httpContext.Response.Body);
    string json = await reader.ReadToEndAsync();
    return JsonSerializer.Deserialize<ApiResponseDto<object>>(json,  _jsonOptions)!;
  }

  [Test]
  public async Task TryHandleAsync_AnyException_ReturnsTrue()
  {
    // Arrange
    DefaultHttpContext httpContext = CreateHttpContext();
    Exception exception = new InvalidOperationException("boom");

    // Act
    bool handled = await _sut.TryHandleAsync(httpContext, exception, CancellationToken.None);

    // Assert
    Assert.That(handled, Is.True);
  }

  [Test]
  public async Task TryHandleAsync_ExceptionIsNotFoundException_ReturnsNotFoundStatus()
  {
    // Arrange
    DefaultHttpContext httpContext = CreateHttpContext();
    NotFoundException exception = new("Canteen", Guid.NewGuid());

    // Act
    await _sut.TryHandleAsync(httpContext, exception, CancellationToken.None);
    ApiResponseDto<object> body = await ReadResponseBodyAsync(httpContext);

    // Assert
    Assert.Multiple(() =>
    {
      Assert.That(httpContext.Response.StatusCode, Is.EqualTo(StatusCodes.Status404NotFound));
      Assert.That(body.Success, Is.False);
      Assert.That(body.Message, Is.EqualTo(exception.Message));
    });
  }

  [Test]
  public async Task TryHandleAsync_ExceptionIsValidationException_ReturnsBadRequestStatusWithErrors()
  {
    // Arrange
    DefaultHttpContext httpContext = CreateHttpContext();
    List<string> errors = ["Name is required", "Email is invalid"];
    ValidationException exception = new(errors);

    // Act
    await _sut.TryHandleAsync(httpContext, exception, CancellationToken.None);
    ApiResponseDto<object> body = await ReadResponseBodyAsync(httpContext);

    // Assert
    Assert.Multiple(() =>
    {
      Assert.That(httpContext.Response.StatusCode, Is.EqualTo(StatusCodes.Status400BadRequest));
      Assert.That(body.Success, Is.False);
      Assert.That(body.Errors, Is.EquivalentTo(errors));
    });
  }

  [Test]
  public async Task TryHandleAsync_ExceptionIsUnauthorizedAccessException_ReturnsUnauthorizedStatus()
  {
    // Arrange
    DefaultHttpContext httpContext = CreateHttpContext();
    UnauthorizedAccessException exception = new("Not allowed");

    // Act
    await _sut.TryHandleAsync(httpContext, exception, CancellationToken.None);
    ApiResponseDto<object> body = await ReadResponseBodyAsync(httpContext);

    // Assert
    Assert.Multiple(() =>
    {
      Assert.That(httpContext.Response.StatusCode, Is.EqualTo(StatusCodes.Status401Unauthorized));
      Assert.That(body.Success, Is.False);
    });
  }

  [Test]
  public async Task TryHandleAsync_ExceptionIsUnmapped_ReturnsInternalServerErrorStatusWithGenericMessage()
  {
    // Arrange
    DefaultHttpContext httpContext = CreateHttpContext();
    Exception exception = new InvalidOperationException("some internal detail that should not leak");

    // Act
    await _sut.TryHandleAsync(httpContext, exception, CancellationToken.None);
    ApiResponseDto<object> body = await ReadResponseBodyAsync(httpContext);

    // Assert
    Assert.Multiple(() =>
    {
      Assert.That(httpContext.Response.StatusCode, Is.EqualTo(StatusCodes.Status500InternalServerError));
      Assert.That(body.Success, Is.False);
      Assert.That(body.Message, Does.Not.Contain("some internal detail"));
    });
  }

  [Test]
  public async Task TryHandleAsync_AnyException_SetsJsonContentType()
  {
    // Arrange
    DefaultHttpContext httpContext = CreateHttpContext();
    Exception exception = new InvalidOperationException("boom");

    // Act
    await _sut.TryHandleAsync(httpContext, exception, CancellationToken.None);

    // Assert
    Assert.That(httpContext.Response.ContentType, Does.StartWith("application/json"));
  }
}
