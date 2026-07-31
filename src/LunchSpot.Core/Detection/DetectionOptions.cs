namespace LunchSpot.Core.Detection;

public class DetectionOptions
{
  public const string SectionName = "Detection";

  public string ModelFileName { get; init; } = "yolo11n.onnx";
}
