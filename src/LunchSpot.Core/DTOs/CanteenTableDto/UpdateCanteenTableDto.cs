using LunchSpot.Core.DTOs.PointDto;

namespace LunchSpot.Core.DTOs.CanteenTableDto;

public class UpdateCanteenTableDto
{
  public string Name { get; init; } = string.Empty;
  public ICollection<UpdatePointDto> Points { get; init; } = new List<UpdatePointDto>();
}

