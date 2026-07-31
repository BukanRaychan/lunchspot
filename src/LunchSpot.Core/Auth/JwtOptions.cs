namespace LunchSpot.Core.Auth;

public class JwtOptions
{
  public const string SectionName = "Jwt";

  public string Issuer { get; init; } = string.Empty;
  public string Audience { get; init; } = string.Empty;
  public string Key { get; init; } = string.Empty;
  public int AccessTokenExpiryMinutes { get; init; } = 60;
  public int RefreshTokenExpiryDays { get; init; } = 7;
}
