using LunchSpot.Core.DTOs.PointDto;

namespace LunchSpot.Core.DTOs.CanteenTableDto;

public class CreateCanteenTableDto
{
  public Guid CanteenId { get; init; }
  public string Name { get; init; } = string.Empty;
  public ICollection<CreatePointDto> Points { get; init; } = new List<CreatePointDto>();
}

