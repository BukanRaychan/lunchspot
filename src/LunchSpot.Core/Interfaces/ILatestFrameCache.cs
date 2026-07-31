namespace LunchSpot.Core.Interfaces;

public interface ILatestFrameCache
{
  void Set(Guid cameraSettingId, byte[] frameBytes);

  bool TryGet(Guid cameraSettingId, out byte[]? frameBytes);

  void Remove(Guid cameraSettingId);
}
