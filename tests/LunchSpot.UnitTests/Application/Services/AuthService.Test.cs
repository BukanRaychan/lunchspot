using Ardalis.Specification;
using Ardalis.SharedKernel;
using LunchSpot.Application.Services.Authentication;
using LunchSpot.Core.Auth;
using LunchSpot.Core.DTOs.AuthDto;
using LunchSpot.Core.DTOs.Common;
using LunchSpot.Core.Interfaces;
using LunchSpot.Core.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using NSubstitute;
using NUnit.Framework;

namespace LunchSpot.UnitTests.Application.Services;

[TestFixture]
public class AuthServiceTest
{
  private UserManager<ApplicationUser> _userManager = null!;
  private ITokenService _tokenService = null!;
  private IRepository<RefreshToken> _refreshTokenRepository = null!;
  private JwtOptions _jwtOptions = null!;
  private AuthService _sut = null!;

  [SetUp]
  public void SetUp()
  {
    IUserStore<ApplicationUser> store = Substitute.For<IUserStore<ApplicationUser>>();
    _userManager = Substitute.For<UserManager<ApplicationUser>>(store, null, null, null, null, null, null, null, null);
    _tokenService = Substitute.For<ITokenService>();
    _refreshTokenRepository = Substitute.For<IRepository<RefreshToken>>();
    _jwtOptions = new JwtOptions
    {
      Issuer = "LunchSpot.Api",
      Audience = "LunchSpot.Client",
      Key = "unit-test-signing-key-not-for-production-use",
      AccessTokenExpiryMinutes = 60,
      RefreshTokenExpiryDays = 7
    };

    _sut = new AuthService(_userManager, _tokenService, _refreshTokenRepository, Options.Create(_jwtOptions));
  }

  [TearDown]
  public void TearDown()
  {
    _userManager.Dispose();
  }

  [Test]
  public async Task LoginAsync_UserDoesNotExist_ReturnsError()
  {
    // Arrange
    _userManager.FindByEmailAsync("missing@lunchspot.local").Returns((ApplicationUser?)null);

    // Act
    ApiResponseDto<AuthResultDto> result = await _sut.LoginAsync("missing@lunchspot.local", "any-password");

    // Assert
    Assert.That(result.Success, Is.False);
    await _refreshTokenRepository.DidNotReceiveWithAnyArgs().AddAsync(default!);
  }

  [Test]
  public async Task LoginAsync_PasswordIsIncorrect_ReturnsError()
  {
    // Arrange
    ApplicationUser user = new() { Id = "user-1", Email = "admin@lunchspot.local" };
    _userManager.FindByEmailAsync(user.Email).Returns(user);
    _userManager.CheckPasswordAsync(user, "wrong-password").Returns(false);

    // Act
    ApiResponseDto<AuthResultDto> result = await _sut.LoginAsync(user.Email, "wrong-password");

    // Assert
    Assert.That(result.Success, Is.False);
  }

  [Test]
  public async Task LoginAsync_CredentialsAreValid_ReturnsSuccessWithTokens()
  {
    // Arrange
    ApplicationUser user = new() { Id = "user-1", Email = "admin@lunchspot.local" };
    _userManager.FindByEmailAsync(user.Email).Returns(user);
    _userManager.CheckPasswordAsync(user, "Admin123!").Returns(true);
    _tokenService.GenerateAccessToken(user).Returns("access-token");
    _tokenService.GenerateRefreshToken().Returns("refresh-token");

    // Act
    ApiResponseDto<AuthResultDto> result = await _sut.LoginAsync(user.Email, "Admin123!");

    Assert.Multiple(() =>
    {
      // Assert
      Assert.That(result.Success, Is.True);
      Assert.That(result.Data, Is.Not.Null);
    });
    Assert.Multiple(() =>
    {
      Assert.That(result.Data!.AccessToken, Is.EqualTo("access-token"));
      Assert.That(result.Data.RefreshToken, Is.EqualTo("refresh-token"));
      Assert.That(result.Data.AccessTokenExpiresAt, Is.GreaterThan(DateTime.UtcNow));
    });
  }

  [Test]
  public async Task LoginAsync_CredentialsAreValid_PersistsRefreshTokenForTheAuthenticatedUser()
  {
    // Arrange
    ApplicationUser user = new() { Id = "user-1", Email = "admin@lunchspot.local" };
    _userManager.FindByEmailAsync(user.Email).Returns(user);
    _userManager.CheckPasswordAsync(user, "Admin123!").Returns(true);
    _tokenService.GenerateAccessToken(user).Returns("access-token");
    _tokenService.GenerateRefreshToken().Returns("refresh-token");

    // Act
    await _sut.LoginAsync(user.Email, "Admin123!");

    // Assert
    await _refreshTokenRepository.Received(1).AddAsync(
      Arg.Is<RefreshToken>(rt => rt.UserId == user.Id && rt.Token == "refresh-token"),
      Arg.Any<CancellationToken>());
  }

  [Test]
  public async Task LogoutAsync_RefreshTokenDoesNotExist_ReturnsError()
  {
    // Arrange
    _refreshTokenRepository
      .FirstOrDefaultAsync(Arg.Any<ISpecification<RefreshToken>>(), Arg.Any<CancellationToken>())
      .Returns((RefreshToken?)null);

    // Act
    ApiResponseDto<string> result = await _sut.LogoutAsync("unknown-token");

    // Assert
    Assert.That(result.Success, Is.False);
  }

  [Test]
  public async Task LogoutAsync_RefreshTokenIsAlreadyRevoked_ReturnsError()
  {
    // Arrange
    RefreshToken token = new()
    {
      Token = "already-revoked",
      UserId = "user-1",
      ExpiresAt = DateTime.UtcNow.AddDays(1),
      RevokedAt = DateTime.UtcNow.AddMinutes(-1)
    };

    _refreshTokenRepository
      .FirstOrDefaultAsync(Arg.Any<ISpecification<RefreshToken>>(), Arg.Any<CancellationToken>())
      .Returns(token);

    // Act
    ApiResponseDto<string> result = await _sut.LogoutAsync(token.Token);

    // Assert
    Assert.That(result.Success, Is.False);
  }

  [Test]
  public async Task LogoutAsync_RefreshTokenIsExpired_ReturnsError()
  {
    // Arrange
    RefreshToken token = new()
    {
      Token = "expired-token",
      UserId = "user-1",
      ExpiresAt = DateTime.UtcNow.AddDays(-1)
    };

    _refreshTokenRepository
      .FirstOrDefaultAsync(Arg.Any<ISpecification<RefreshToken>>(), Arg.Any<CancellationToken>())
      .Returns(token);

    // Act
    ApiResponseDto<string> result = await _sut.LogoutAsync(token.Token);

    // Assert
    Assert.That(result.Success, Is.False);
  }

  [Test]
  public async Task LogoutAsync_RefreshTokenIsValid_ReturnsSuccessAndRevokesToken()
  {
    // Arrange
    RefreshToken token = new()
    {
      Token = "valid-token",
      UserId = "user-1",
      ExpiresAt = DateTime.UtcNow.AddDays(1)
    };

    _refreshTokenRepository
      .FirstOrDefaultAsync(Arg.Any<ISpecification<RefreshToken>>(), Arg.Any<CancellationToken>())
      .Returns(token);

    // Act
    ApiResponseDto<string> result = await _sut.LogoutAsync(token.Token);

    // Assert
    Assert.Multiple(() =>
    {
      Assert.That(result.Success, Is.True);
      Assert.That(token.RevokedAt, Is.Not.Null);
    });
    await _refreshTokenRepository.Received(1).UpdateAsync(token, Arg.Any<CancellationToken>());
  }
}
