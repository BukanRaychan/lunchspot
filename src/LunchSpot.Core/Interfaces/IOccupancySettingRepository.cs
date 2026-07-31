namespace LunchSpot.Core.Interfaces;

using Models;

public interface IOccupancySettingRepository
{
    Task<OccupancySetting> GetAsync();
    Task<OccupancySetting> UpdateAsync(OccupancySetting setting);
}
