namespace LunchSpot.Core.DTOs.CanteenDto;

public class CanteenResponseDto
{
  public Guid Id { get; init; }
  public string Name { get; init; } = string.Empty;
  public DateTime CreatedAt { get; init; }
  public DateTime UpdatedAt { get; init; }
}
