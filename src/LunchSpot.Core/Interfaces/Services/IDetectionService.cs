namespace LunchSpot.Core.Interfaces.Services;

public interface IDetectionService
{
  Task RunDetectionLoopAsync(Guid cameraSettingId, CancellationToken cancellationToken);
}
