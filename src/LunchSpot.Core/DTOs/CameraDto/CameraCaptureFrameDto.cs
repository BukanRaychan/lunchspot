namespace LunchSpot.Core.DTOs.CameraDto;

public record CameraCaptureFrameDto
{
  public string Image { get; init; } = string.Empty;
  public int Width { get; init; } = 1280;
  public int Height { get; init; } = 720;
}