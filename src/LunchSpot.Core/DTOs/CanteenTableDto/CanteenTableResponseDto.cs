using LunchSpot.Core.DTOs.PointDto;
using LunchSpot.Core.DTOs.StatusDto;

namespace LunchSpot.Core.DTOs.CanteenTableDto;

public record CanteenTableResponseDto
{
  public Guid Id { get; init; } = Guid.NewGuid();
    public string Name { get; init; } = string.Empty;
    public StatusResponseDto? Status { get; init; }
    public int? InterfacePositionX { get; init; }
    public int? InterfacePositionY { get; init; }
    public int NSidedPolygon { get; init; }
    public double ContainerAreaWidth { get; init; }
    public double ContainerAreaHeight { get; init; }
    public ICollection<PointResponseDto> Points { get; init; } = new List<PointResponseDto>();
}
