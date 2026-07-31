namespace LunchSpot.Core.Models;

public class CanteenTable
{
  public Guid Id { get; set; } = Guid.NewGuid();
  public Guid CanteenId { get; init; }
  public string Name { get; init; } = string.Empty;
  public int? StatusId { get; set; }
  public int? InterfacePositionX { get; set; }
  public int? InterfacePositionY { get; set; }
  public int NSidedPolygon { get; set; }
  public double ContainerAreaWidth { get; set; }
  public double ContainerAreaHeight { get; set; }
  public DateTime UpdatedAt { get; set; }

  public Canteen Canteen { get; init; } = null!;
  public Status? Status { get; init; }
  public ICollection<Point> Points { get; init; } = new List<Point>();
}
