namespace LunchSpot.Core.DTOs.CameraDto;

public class CreateCameraSettingDto
{
  public Guid? CanteenId { get; init; }
  public string DevicePath { get; init; } = string.Empty;
  public string DeviceName { get; init; } = string.Empty;
  public int DelayedIntervalSeconds { get; init; }
}
