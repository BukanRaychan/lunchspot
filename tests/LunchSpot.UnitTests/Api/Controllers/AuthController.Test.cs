using LunchSpot.Api.Controllers;
using LunchSpot.Core.DTOs.AuthDto;
using LunchSpot.Core.DTOs.Common;
using LunchSpot.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;
using NSubstitute;
using NUnit.Framework;

namespace LunchSpot.UnitTests.Api.Controllers;

[TestFixture]
public class AuthControllerTest
{
  private IAuthService _authService = null!;
  private AuthController _sut = null!;

  [SetUp]
  public void SetUp()
  {
    _authService = Substitute.For<IAuthService>();
    _sut = new AuthController(_authService);
  }

  [Test]
  public async Task Login_LoginSucceeds_ReturnsOkWithResult()
  {
    // Arrange
    LoginRequestDto request = new("admin@lunchspot.local", "Admin123!");
    ApiResponseDto<AuthResultDto> serviceResult = ApiResponseDto<AuthResultDto>.SuccessResult(
      new AuthResultDto("access-token", "refresh-token", DateTime.UtcNow.AddHours(1)));

    _authService.LoginAsync(request.Email, request.Password, Arg.Any<CancellationToken>())
      .Returns(serviceResult);

    // Act
    IActionResult actionResult = await _sut.Login(request, CancellationToken.None);

    // Assert
    Assert.That(actionResult, Is.InstanceOf<OkObjectResult>());
    OkObjectResult okResult = (OkObjectResult)actionResult;
    Assert.That(okResult.Value, Is.EqualTo(serviceResult));
  }

  [Test]
  public async Task Login_LoginFails_ReturnsBadRequestWithResult()
  {
    // Arrange
    LoginRequestDto request = new("admin@lunchspot.local", "WrongPassword");
    ApiResponseDto<AuthResultDto> serviceResult = ApiResponseDto<AuthResultDto>.ErrorResult("Invalid email or password.");

    _authService.LoginAsync(request.Email, request.Password, Arg.Any<CancellationToken>())
      .Returns(serviceResult);

    // Act
    IActionResult actionResult = await _sut.Login(request, CancellationToken.None);

    // Assert
    Assert.That(actionResult, Is.InstanceOf<BadRequestObjectResult>());
    BadRequestObjectResult badRequestResult = (BadRequestObjectResult)actionResult;
    Assert.That(badRequestResult.Value, Is.EqualTo(serviceResult));
  }

  [Test]
  public async Task Login_Invoked_PassesSuppliedCredentialsToAuthService()
  {
    // Arrange
    LoginRequestDto request = new("someone@lunchspot.local", "Password123!");
    CancellationToken cancellationToken = new CancellationTokenSource().Token;

    _authService.LoginAsync(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<CancellationToken>())
      .Returns(ApiResponseDto<AuthResultDto>.ErrorResult("Invalid email or password."));

    // Act
    await _sut.Login(request, cancellationToken);

    // Assert
    await _authService.Received(1).LoginAsync(request.Email, request.Password, cancellationToken);
  }

  [Test]
  public async Task Logout_LogoutSucceeds_ReturnsOkWithResult()
  {
    // Arrange
    LogoutRequestDto request = new("valid-refresh-token");
    ApiResponseDto<string> serviceResult = ApiResponseDto<string>.SuccessResult("Logged out successfully.");

    _authService.LogoutAsync(request.RefreshToken, Arg.Any<CancellationToken>())
      .Returns(serviceResult);

    // Act
    IActionResult actionResult = await _sut.Logout(request, CancellationToken.None);

    // Assert
    Assert.That(actionResult, Is.InstanceOf<OkObjectResult>());
    OkObjectResult okResult = (OkObjectResult)actionResult;
    Assert.That(okResult.Value, Is.EqualTo(serviceResult));
  }

  [Test]
  public async Task Logout_RefreshTokenIsInvalid_ReturnsBadRequestWithResult()
  {
    // Arrange
    LogoutRequestDto request = new("invalid-or-expired-token");
    ApiResponseDto<string> serviceResult = ApiResponseDto<string>.ErrorResult("Invalid refresh token.");

    _authService.LogoutAsync(request.RefreshToken, Arg.Any<CancellationToken>())
      .Returns(serviceResult);

    // Act
    IActionResult actionResult = await _sut.Logout(request, CancellationToken.None);

    // Assert
    Assert.That(actionResult, Is.InstanceOf<BadRequestObjectResult>());
    BadRequestObjectResult badRequestResult = (BadRequestObjectResult)actionResult;
    Assert.That(badRequestResult.Value, Is.EqualTo(serviceResult));
  }

  [Test]
  public async Task Logout_Invoked_PassesSuppliedRefreshTokenToAuthService()
  {
    // Arrange
    LogoutRequestDto request = new("some-refresh-token");
    CancellationToken cancellationToken = new CancellationTokenSource().Token;

    _authService.LogoutAsync(Arg.Any<string>(), Arg.Any<CancellationToken>())
      .Returns(ApiResponseDto<string>.ErrorResult("Invalid refresh token."));

    // Act
    await _sut.Logout(request, cancellationToken);

    // Assert
    await _authService.Received(1).LogoutAsync(request.RefreshToken, cancellationToken);
  }
}
