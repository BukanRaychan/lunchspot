using LunchSpot.Core.Models;

namespace LunchSpot.Core.DTOs.Common;

public class TableOccupancyResult
{
  public Dictionary<Guid, bool> Occupancies { get; init; } = new();
  public List<CanteenTable> EvaluatedTables { get; init; } = [];
}
