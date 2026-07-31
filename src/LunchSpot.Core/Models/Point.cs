namespace LunchSpot.Core.Models;

public class Point
{
  public int Id { get; init; }
  public double X { get; init; }
  public double Y { get; init; }
  public Guid CanteenTableId { get; init; }

  public CanteenTable CanteenTable { get; init; } = null!;
}
