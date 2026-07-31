namespace LunchSpot.Core.Models;

public class Status
{
  public int Id { get; init; }
  public string Name { get; init; } = string.Empty;
  public ICollection<CanteenTable> CanteenTables { get; init; } = new List<CanteenTable>();
}
