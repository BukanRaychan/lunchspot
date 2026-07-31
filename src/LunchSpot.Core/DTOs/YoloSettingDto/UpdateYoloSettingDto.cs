namespace LunchSpot.Core.DTOs.YoloSettingDto;

public class UpdateYoloSettingDto
{
  public double ConfidenceThreshold { get; init; }
  public double IouThreshold { get; init; }
}
