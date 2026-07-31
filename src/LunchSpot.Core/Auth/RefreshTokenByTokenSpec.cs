using Ardalis.Specification;
using LunchSpot.Core.Models;

namespace LunchSpot.Core.Auth;

public sealed class RefreshTokenByTokenSpec : Specification<RefreshToken>
{
  public RefreshTokenByTokenSpec(string token)
  {
    Query.Where(rt => rt.Token == token);
  }
}
