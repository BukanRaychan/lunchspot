namespace LunchSpot.Core.Models;

public class YoloSetting
{
  public int Id { get; init; }
  public double ConfidenceThreshold { get; set; } = 0.25;
  public double IouThreshold { get; set; } = 0.7;
}
