using LunchSpot.Core.Interfaces;
using LunchSpot.Core.Models;
using LunchSpot.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace LunchSpot.Infrastructure.Repositories;

public class OccupancySettingRepository(AppDbContext dbContext) : IOccupancySettingRepository
{
  public async Task<OccupancySetting> GetAsync()
    {
        OccupancySetting? setting = await dbContext.OccupancySettings.FirstOrDefaultAsync();

        if (setting != null)
        {
          return setting;
        }

        setting = new OccupancySetting();
        dbContext.OccupancySettings.Add(setting);
        await dbContext.SaveChangesAsync();

        return setting;
    }

    public async Task<OccupancySetting> UpdateAsync(OccupancySetting setting)
    {   
        OccupancySetting existing = await GetAsync();
        
        existing.PersonEnterThresholdSeconds = setting.PersonEnterThresholdSeconds;
        existing.PersonExitThresholdSeconds = setting.PersonExitThresholdSeconds;
        existing.MinimumOverlapThreshold = setting.MinimumOverlapThreshold;
        existing.CacheDuration = setting.CacheDuration;

        await dbContext.SaveChangesAsync();
        return existing;
    }
}
