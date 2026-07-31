namespace LunchSpot.Core.DTOs.AuthDto;

public record AuthResultDto(string AccessToken, string RefreshToken, DateTime AccessTokenExpiresAt);
