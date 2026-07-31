using LunchSpot.Core.Interfaces;
using LunchSpot.Core.Models;
using LunchSpot.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace LunchSpot.Infrastructure.Repositories;

public class YoloSettingRepository(AppDbContext dbContext) : IYoloSettingRepository
{
  public async Task<YoloSetting> GetSettingAsync()
  {
    YoloSetting? setting = await dbContext.YoloSettings.FirstOrDefaultAsync();

    if (setting != null)
    {
      return setting;
    }

    setting = new YoloSetting();
    dbContext.YoloSettings.Add(setting);
    await dbContext.SaveChangesAsync();

    return setting;
  }

  public async Task<YoloSetting> UpdateSettingAsync(YoloSetting setting)
  {
    YoloSetting existing = await GetSettingAsync();

    existing.ConfidenceThreshold = setting.ConfidenceThreshold;
    existing.IouThreshold = setting.IouThreshold;

    await dbContext.SaveChangesAsync();

    return existing;
  }
}
