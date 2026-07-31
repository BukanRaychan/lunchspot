using System.Collections.Concurrent;
using LunchSpot.Core.Interfaces;

namespace LunchSpot.Infrastructure.Services;

public class LatestFrameCache : ILatestFrameCache
{
  private readonly ConcurrentDictionary<Guid, byte[]> _frames = new();

  public void Set(Guid cameraSettingId, byte[] frameBytes)
  {
    _frames[cameraSettingId] = frameBytes;
  }

  public bool TryGet(Guid cameraSettingId, out byte[]? frameBytes)
  {
    return _frames.TryGetValue(cameraSettingId, out frameBytes);
  }

  public void Remove(Guid cameraSettingId)
  {
    _frames.TryRemove(cameraSettingId, out _);
  }
}
