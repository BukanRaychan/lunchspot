namespace LunchSpot.Core.Interfaces.Services;

using DTOs.Common;

public interface ITableStateTracker
{
    Task ProcessOccupancyResultAsync(TableOccupancyResult occupancyResult);
    void InvalidateSettingCache();
}
