namespace LunchSpot.Core.Detection;

public class DetectionResult
{
  public int FrameWidth { get; set; }
  public int FrameHeight { get; set; }
  public List<DetectedPerson> People { get; init; } = [];
}
