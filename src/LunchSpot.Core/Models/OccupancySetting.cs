namespace LunchSpot.Core.Models;

public class OccupancySetting
{
  public int Id { get; init; }
  public double PersonEnterThresholdSeconds { get; set; } = 3;
  public double PersonExitThresholdSeconds { get; set; } = 6;
  public double MinimumOverlapThreshold {get; set;} = 0.05;
  public TimeSpan CacheDuration { get; set; } = TimeSpan.FromMinutes(1);
}