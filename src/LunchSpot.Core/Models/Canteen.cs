namespace LunchSpot.Core.Models;

public class Canteen
{
  public Guid Id { get; set; } = Guid.NewGuid();
  public string Name { get; init; } = string.Empty;
  public DateTime CreatedAt { get; set; }
  public DateTime UpdatedAt { get; set; }
  public ICollection<CanteenTable> CanteenTables { get; init; } = new List<CanteenTable>();
  public CameraSetting? CameraSetting { get; init; }
}
