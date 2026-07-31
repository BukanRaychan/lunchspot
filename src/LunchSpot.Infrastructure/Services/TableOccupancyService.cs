using LunchSpot.Core.Detection;
using LunchSpot.Core.DTOs.Common;
using LunchSpot.Core.Interfaces;
using LunchSpot.Core.Interfaces.Services;
using LunchSpot.Core.Models;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.Collections.Concurrent;

namespace LunchSpot.Infrastructure.Services;

public class TableOccupancyService(
  IServiceScopeFactory scopeFactory,
  ILogger<TableOccupancyService> logger)
  : ITableOccupancyService
{
  private readonly ConcurrentDictionary<Guid, List<CanteenTable>> _cachedTables = new();
  private OccupancySetting? _cachedSetting;
  private DateTime _cacheTimestamp = DateTime.MinValue;

  public async Task<OperationResultDto<TableOccupancyResult>> DetectOccupancyAsync(Guid canteenId, DetectionResult detectionResult)
  {
    TimeSpan cacheDuration = _cachedSetting?.CacheDuration ?? TimeSpan.FromMinutes(1);

    if (_cachedSetting == null || !_cachedTables.TryGetValue(canteenId, out var tables) || DateTime.UtcNow - _cacheTimestamp > cacheDuration)
    {
      using IServiceScope scope = scopeFactory.CreateScope();
      IOccupancySettingRepository occupancySettingRepository = scope.ServiceProvider.GetRequiredService<IOccupancySettingRepository>();
      ICanteenTableRepository canteenTableRepository = scope.ServiceProvider.GetRequiredService<ICanteenTableRepository>();

      _cachedSetting = await occupancySettingRepository.GetAsync();
      List<CanteenTable> fetchedTables = await canteenTableRepository.GetListByCanteenIdAsync(canteenId);
      tables = fetchedTables;
      _cachedTables[canteenId] = tables;
      _cacheTimestamp = DateTime.UtcNow;
    }

    OccupancySetting setting = _cachedSetting;

    List<PersonTableOverlap> overlapCalculations = [];
    overlapCalculations.AddRange(
      from table in tables 
      let polygon = table.Points.OrderBy(p => p.Id).ToList() 
      where polygon.Count >= 3 
      from person in detectionResult.People 
      let area = GetOverlapArea(person.BoundingBox, polygon) 
      let personArea = person.BoundingBox.Width * person.BoundingBox.Height 
      let overlapping = area > 0 && (double)personArea > 0 
      where overlapping 
      let overlapPercentage = area / personArea 
      where overlapPercentage >= setting.MinimumOverlapThreshold 
      select new PersonTableOverlap(person, table, area));

    overlapCalculations = overlapCalculations.OrderByDescending(o => o.Area).ToList();

    TableOccupancyResult result = new TableOccupancyResult
    {
      EvaluatedTables = tables
    };
    
    foreach (CanteenTable table in tables) result.Occupancies[table.Id] = false;

    HashSet<DetectedPerson> assignedPeople = [];

    foreach (var overlap in overlapCalculations.Where(overlap => !assignedPeople.Contains(overlap.Person)))
    {
      result.Occupancies[overlap.Table.Id] = true;
      assignedPeople.Add(overlap.Person);
    }

    int occupiedCount = result.Occupancies.Values.Count(v => v);
    
    List<string> tableDetails = tables.Select(t => 
        $"{(string.IsNullOrWhiteSpace(t.Name) ? t.Id.ToString() : t.Name)}: {(result.Occupancies[t.Id] ? "Occupied" : "Empty")}")
        .ToList();
    string detailedLog = string.Join(", ", tableDetails);

    logger.LogInformation("Occupancy detection result for Canteen {CanteenId}: {OccupiedCount}/{TotalCount} tables occupied. Details: [{DetailedLog}]", 
      canteenId, occupiedCount, tables.Count, detailedLog);

    return OperationResultDto<TableOccupancyResult>.SuccessResult(result, "Occupancy detection completed.");
  }

  public void InvalidateTableCache(Guid canteenId)
  {
    _cachedTables.TryRemove(canteenId, out _);
  }

  public void InvalidateSettingCache()
  {
    _cachedSetting = null;
  }


  private static double GetOverlapArea(BoundingBox box, List<Point> polygon)
  {
    List<Point2D> poly = polygon.Select(p => new Point2D(p.X, p.Y)).ToList();

    poly = ClipPolygon(poly, true, box.X, true);
    poly = ClipPolygon(poly, true, box.X + box.Width, false);
    poly = ClipPolygon(poly, false, box.Y, true);
    poly = ClipPolygon(poly, false, box.Y + box.Height, false);

    return CalculatePolygonArea(poly);
  }

  private static List<Point2D> ClipPolygon(List<Point2D> poly, bool isVertical, double edgeValue, bool keepGreater)
  {
    List<Point2D> clipped = [];

    bool noPoints = poly.Count == 0;
     
    if (noPoints) return clipped;

    for (int i = 0; i < poly.Count; i++)
    {
      Point2D current = poly[i];
      Point2D prev = poly[(i == 0) ? poly.Count - 1 : i - 1];

      bool currentInside = isVertical 
          ? (keepGreater ? current.X >= edgeValue : current.X <= edgeValue)
          : (keepGreater ? current.Y >= edgeValue : current.Y <= edgeValue);

      bool prevInside = isVertical 
          ? (keepGreater ? prev.X >= edgeValue : prev.X <= edgeValue)
          : (keepGreater ? prev.Y >= edgeValue : prev.Y <= edgeValue);

      switch (currentInside)
      {
        case true when prevInside:
          clipped.Add(current);
          break;
        case true when !prevInside:
          clipped.Add(GetIntersection(prev, current, isVertical, edgeValue));
          clipped.Add(current);
          break;
        case false when prevInside:
          clipped.Add(GetIntersection(prev, current, isVertical, edgeValue));
          break;
      }
    }
    return clipped;
  }

  private static Point2D GetIntersection(Point2D p1, Point2D p2, bool isVertical, double edgeValue)
  {
    if (isVertical)
    {
      double y = p1.Y + (p2.Y - p1.Y) * (edgeValue - p1.X) / (p2.X - p1.X);
      return new Point2D(edgeValue, y);
    }

    double x = p1.X + (p2.X - p1.X) * (edgeValue - p1.Y) / (p2.Y - p1.Y);
    return new Point2D(x, edgeValue);
  }

  private static double CalculatePolygonArea(List<Point2D> poly)
  {
    bool hasNoArea = poly.Count < 3;

    if (hasNoArea) return 0;

    double area = 0;
    for (int i = 0; i < poly.Count; i++)
    {
      Point2D p1 = poly[i];
      Point2D p2 = poly[(i + 1) % poly.Count];
      area += (p1.X * p2.Y) - (p2.X * p1.Y);
    }
    return Math.Abs(area / 2.0);
  }
}

public record PersonTableOverlap(DetectedPerson Person, CanteenTable Table, double Area);
public record Point2D(double X, double Y);
