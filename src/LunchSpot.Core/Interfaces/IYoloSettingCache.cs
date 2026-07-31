using LunchSpot.Core.Models;

namespace LunchSpot.Core.Interfaces;

public interface IYoloSettingCache
{
  YoloSetting CurrentValue { get; }

  void Set(YoloSetting setting);
}
