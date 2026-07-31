using Ardalis.SharedKernel;
using LunchSpot.Core.Auth;
using LunchSpot.Core.DTOs.AuthDto;
using LunchSpot.Core.DTOs.Common;
using LunchSpot.Core.Interfaces;
using LunchSpot.Core.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace LunchSpot.Application.Services.Authentication;

public class AuthService(
  UserManager<ApplicationUser> userManager,
  ITokenService tokenService,
  IRepository<RefreshToken> refreshTokenRepository,
  IOptions<JwtOptions> jwtOptions)
  : IAuthService
{
  private readonly JwtOptions _jwtOptions = jwtOptions.Value;

  public async Task<ApiResponseDto<AuthResultDto>> LoginAsync(string email, string password, CancellationToken cancellationToken = default)
  {
    ApplicationUser? user = await userManager.FindByEmailAsync(email);
    if (user is null || !await userManager.CheckPasswordAsync(user, password))
    {
      return ApiResponseDto<AuthResultDto>.ErrorResult("Invalid email or password.");
    }

    string accessToken = tokenService.GenerateAccessToken(user);
    DateTime accessTokenExpiresAt = DateTime.UtcNow.AddMinutes(_jwtOptions.AccessTokenExpiryMinutes);

    RefreshToken refreshToken = new RefreshToken
    {
      Token = tokenService.GenerateRefreshToken(),
      UserId = user.Id,
      ExpiresAt = DateTime.UtcNow.AddDays(_jwtOptions.RefreshTokenExpiryDays)
    };
    await refreshTokenRepository.AddAsync(refreshToken, cancellationToken);

    return ApiResponseDto<AuthResultDto>.SuccessResult(new AuthResultDto(accessToken, refreshToken.Token, accessTokenExpiresAt));
  }

  public async Task<ApiResponseDto<string>> LogoutAsync(string refreshToken, CancellationToken cancellationToken = default)
  {
    RefreshToken? token = await refreshTokenRepository.FirstOrDefaultAsync(new RefreshTokenByTokenSpec(refreshToken), cancellationToken);
    if (token is null || !token.IsActive)
    {
      return ApiResponseDto<string>.ErrorResult("Invalid refresh token.");
    }

    token.RevokedAt = DateTime.UtcNow;
    await refreshTokenRepository.UpdateAsync(token, cancellationToken);

    return ApiResponseDto<string>.SuccessResult("Logged out successfully.");
  }
}
