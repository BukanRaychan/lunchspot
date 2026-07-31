using LunchSpot.Core.Interfaces;
using LunchSpot.Core.Models;

namespace LunchSpot.Infrastructure.Services;

public class YoloSettingCache : IYoloSettingCache
{
  private volatile YoloSetting _currentValue = new();

  public YoloSetting CurrentValue => _currentValue;

  public void Set(YoloSetting setting)
  {
    _currentValue = setting;
  }
}
