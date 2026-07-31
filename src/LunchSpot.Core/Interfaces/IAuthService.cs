using LunchSpot.Core.DTOs.AuthDto;
using LunchSpot.Core.DTOs.Common;

namespace LunchSpot.Core.Interfaces;

public interface IAuthService
{
  Task<ApiResponseDto<AuthResultDto>> LoginAsync(string email, string password, CancellationToken cancellationToken = default);
  Task<ApiResponseDto<string>> LogoutAsync(string refreshToken, CancellationToken cancellationToken = default);
}
