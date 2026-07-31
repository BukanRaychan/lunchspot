namespace LunchSpot.Core.DTOs.YoloSettingDto;

public class YoloSettingResponseDto
{
  public int Id { get; init; }
  public double ConfidenceThreshold { get; init; }
  public double IouThreshold { get; init; }
}
