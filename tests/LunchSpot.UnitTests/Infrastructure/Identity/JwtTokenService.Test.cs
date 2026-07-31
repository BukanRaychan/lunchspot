using System.IdentityModel.Tokens.Jwt;
using LunchSpot.Core.Auth;
using LunchSpot.Core.Models;
using LunchSpot.Infrastructure.Identity;
using Microsoft.Extensions.Options;
using NUnit.Framework;

namespace LunchSpot.UnitTests.Infrastructure.Identity;

[TestFixture]
public class JwtTokenServiceTest
{
  private JwtOptions _jwtOptions = null!;
  private JwtTokenService _sut = null!;

  [SetUp]
  public void SetUp()
  {
    _jwtOptions = new JwtOptions
    {
      Issuer = "LunchSpot.Api",
      Audience = "LunchSpot.Client",
      Key = "unit-test-signing-key-at-least-32-characters-long",
      AccessTokenExpiryMinutes = 60
    };

    _sut = new JwtTokenService(Options.Create(_jwtOptions));
  }

  [Test]
  public void GenerateAccessToken_Called_ReturnsTokenContainingTheUsersIdAndEmail()
  {
    // Arrange
    ApplicationUser user = new() { Id = "user-1", Email = "admin@lunchspot.local" };

    // Act
    string token = _sut.GenerateAccessToken(user);

    // Assert
    JwtSecurityToken parsedToken = new JwtSecurityTokenHandler().ReadJwtToken(token);
    Assert.Multiple(() =>
    {
      Assert.That(parsedToken.Claims, Has.Some.Matches<System.Security.Claims.Claim>(
        c => c.Type == JwtRegisteredClaimNames.Sub && c.Value == user.Id));
      Assert.That(parsedToken.Claims, Has.Some.Matches<System.Security.Claims.Claim>(
        c => c.Type == JwtRegisteredClaimNames.Email && c.Value == user.Email));
    });
  }

  [Test]
  public void GenerateAccessToken_Called_ReturnsTokenWithConfiguredIssuerAndAudience()
  {
    // Arrange
    ApplicationUser user = new() { Id = "user-2", Email = "someone@lunchspot.local" };

    // Act
    string token = _sut.GenerateAccessToken(user);

    // Assert
    JwtSecurityToken parsedToken = new JwtSecurityTokenHandler().ReadJwtToken(token);
    Assert.Multiple(() =>
    {
      Assert.That(parsedToken.Issuer, Is.EqualTo(_jwtOptions.Issuer));
      Assert.That(parsedToken.Audiences, Does.Contain(_jwtOptions.Audience));
    });
  }

  [Test]
  public void GenerateAccessToken_Called_ReturnsTokenThatExpiresAfterConfiguredMinutes()
  {
    // Arrange
    ApplicationUser user = new() { Id = "user-3", Email = "someone@lunchspot.local" };
    DateTime expectedExpiry = DateTime.UtcNow.AddMinutes(_jwtOptions.AccessTokenExpiryMinutes);

    // Act
    string token = _sut.GenerateAccessToken(user);

    // Assert
    JwtSecurityToken parsedToken = new JwtSecurityTokenHandler().ReadJwtToken(token);
    Assert.That(parsedToken.ValidTo, Is.EqualTo(expectedExpiry).Within(TimeSpan.FromMinutes(1)));
  }

  [Test]
  public void GenerateAccessToken_CalledTwice_ReturnsDifferentTokens()
  {
    // Arrange
    ApplicationUser user = new() { Id = "user-4", Email = "someone@lunchspot.local" };

    // Act
    string firstToken = _sut.GenerateAccessToken(user);
    string secondToken = _sut.GenerateAccessToken(user);

    // Assert
    Assert.That(firstToken, Is.Not.EqualTo(secondToken), "each token should carry a unique jti claim");
  }

  [Test]
  public void GenerateRefreshToken_Called_ReturnsANonEmptyBase64String()
  {
    // Act
    string token = _sut.GenerateRefreshToken();

    // Assert
    Assert.That(token, Is.Not.Null.And.Not.Empty);
  }

  [Test]
  public void GenerateRefreshToken_CalledTwice_ReturnsADifferentValue()
  {
    // Act
    string first = _sut.GenerateRefreshToken();
    string second = _sut.GenerateRefreshToken();

    // Assert
    Assert.That(first, Is.Not.EqualTo(second));
  }

  [Test]
  public void GenerateRefreshToken_Called_ReturnsATokenOf64Bytes()
  {
    // Act
    string token = _sut.GenerateRefreshToken();

    // Assert
    Assert.That(Convert.FromBase64String(token), Has.Length.EqualTo(64));
  }
}
