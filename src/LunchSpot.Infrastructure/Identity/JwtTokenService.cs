using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using LunchSpot.Core.Auth;
using LunchSpot.Core.Interfaces;
using LunchSpot.Core.Models;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace LunchSpot.Infrastructure.Identity;

public class JwtTokenService(IOptions<JwtOptions> jwtOptions) : ITokenService
{
  private readonly JwtOptions _jwtOptions = jwtOptions.Value;

  public string GenerateAccessToken(ApplicationUser user)
  {
    List<Claim> claims =
    [
      new(JwtRegisteredClaimNames.Sub, user.Id),
      new(JwtRegisteredClaimNames.Email, user.Email ?? string.Empty),
      new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
      new(ClaimTypes.NameIdentifier, user.Id)
    ];

    SymmetricSecurityKey signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtOptions.Key));
    SigningCredentials credentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);

    JwtSecurityToken token = new JwtSecurityToken(
      issuer: _jwtOptions.Issuer,
      audience: _jwtOptions.Audience,
      claims: claims,
      expires: DateTime.UtcNow.AddMinutes(_jwtOptions.AccessTokenExpiryMinutes),
      signingCredentials: credentials);

    return new JwtSecurityTokenHandler().WriteToken(token);
  }

  public string GenerateRefreshToken()
  {
    return Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
  }
}
