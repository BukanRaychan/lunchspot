namespace LunchSpot.Core.Interfaces;

public interface ICameraDetectionIntervalCache
{
  int? Get(Guid cameraSettingId);

  void Set(Guid cameraSettingId, int delayedIntervalSeconds);

  void Remove(Guid cameraSettingId);
}
