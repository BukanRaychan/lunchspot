namespace LunchSpot.Core.Interfaces;

public interface IDetectionOrchestrator
{
  Task StartCameraAsync(Guid cameraSettingId);

  Task StopCameraAsync(Guid cameraSettingId);

  bool IsRunning(Guid cameraSettingId);
}
