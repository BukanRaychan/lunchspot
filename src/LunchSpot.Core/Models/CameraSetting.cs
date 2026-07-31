namespace LunchSpot.Core.Models;

public class CameraSetting
{
  public Guid Id { get; set; } = Guid.NewGuid();
  public Guid? CanteenId { get; init; }
  public string DevicePath { get; init; } = string.Empty;
  public string DeviceName { get; init; } = string.Empty;
  public int DelayedIntervalSeconds { get; init; }
  public bool IsActive { get; set; }
  public DateTime CreatedAt { get; set; }
  public Canteen? Canteen { get; init; }
}
