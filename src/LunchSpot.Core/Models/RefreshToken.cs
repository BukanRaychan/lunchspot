using Ardalis.SharedKernel;

namespace LunchSpot.Core.Models;

public class RefreshToken : IAggregateRoot
{
  public Guid Id { get; init; } = Guid.NewGuid();
  public string Token { get; init; } = string.Empty;
  public string UserId { get; init; } = string.Empty;
  public DateTime CreatedAt { get; init; } = DateTime.UtcNow;
  public DateTime ExpiresAt { get; init; }
  public DateTime? RevokedAt { get; set; }

  public bool IsActive => RevokedAt is null && DateTime.UtcNow < ExpiresAt;
}
