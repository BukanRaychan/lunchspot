using LunchSpot.Core.Models;

namespace LunchSpot.Core.Interfaces;

public interface ITokenService
{
  string GenerateAccessToken(ApplicationUser user);
  string GenerateRefreshToken();
}
