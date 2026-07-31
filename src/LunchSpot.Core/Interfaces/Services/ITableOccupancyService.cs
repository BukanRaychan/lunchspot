using LunchSpot.Core.Detection;
using LunchSpot.Core.DTOs.Common;

namespace LunchSpot.Core.Interfaces.Services;

public interface ITableOccupancyService
{
  Task<OperationResultDto<TableOccupancyResult>> DetectOccupancyAsync(Guid canteenId, DetectionResult detectionResult);
  void InvalidateTableCache(Guid canteenId);
  void InvalidateSettingCache();
}