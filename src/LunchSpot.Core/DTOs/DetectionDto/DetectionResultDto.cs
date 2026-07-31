
using LunchSpot.Core.DTOs.StatusDto;

namespace LunchSpot.Core.DTOs.DetectionDto;

public record DetectionResultDto
{
  public Guid CanteenTableId { get; init; }
  
  public string? TableName { get; set; }

  public StatusResponseDto? Status { get; init; }
}
