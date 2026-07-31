using LunchSpot.Core.Models;

namespace LunchSpot.Core.Interfaces;

public interface IYoloSettingRepository
{
  Task<YoloSetting> GetSettingAsync();

  Task<YoloSetting> UpdateSettingAsync(YoloSetting setting);
}
