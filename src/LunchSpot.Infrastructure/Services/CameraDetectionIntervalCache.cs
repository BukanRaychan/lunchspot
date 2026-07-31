using System.Collections.Concurrent;
using LunchSpot.Core.Interfaces;

namespace LunchSpot.Infrastructure.Services;

public class CameraDetectionIntervalCache : ICameraDetectionIntervalCache
{
  private readonly ConcurrentDictionary<Guid, int> _cache = new();

  public int? Get(Guid cameraSettingId)
  {
    return _cache.TryGetValue(cameraSettingId, out int value) ? value : null;
  }

  public void Set(Guid cameraSettingId, int delayedIntervalSeconds)
  {
    _cache[cameraSettingId] = delayedIntervalSeconds;
  }

  public void Remove(Guid cameraSettingId)
  {
    _cache.TryRemove(cameraSettingId, out _);
  }
}
