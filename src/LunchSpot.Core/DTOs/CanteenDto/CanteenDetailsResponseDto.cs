using LunchSpot.Core.DTOs.CameraDto;
using LunchSpot.Core.DTOs.CanteenTableDto;

namespace LunchSpot.Core.DTOs.CanteenDto;

public class CanteenDetailsResponseDto
{
  public Guid Id { get; init; } = Guid.NewGuid();
  public string Name { get; init; } = string.Empty;
  public DateTime CreatedAt { get; init; }
  public DateTime UpdatedAt { get; init; }
  public ICollection<CanteenTableResponseDto> CanteenTables { get; init; } = new List<CanteenTableResponseDto>();
  public CameraSettingResponseDto? CameraSetting { get; init; }
}
