using System.Collections.Concurrent;
using LunchSpot.Core.Interfaces;
using LunchSpot.Core.Interfaces.Services;
using LunchSpot.Core.Models;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace LunchSpot.Infrastructure.Services;

public class DetectionOrchestrator(IServiceScopeFactory scopeFactory, ILogger<DetectionOrchestrator> logger)
  : BackgroundService, IDetectionOrchestrator
{
  private readonly ConcurrentDictionary<Guid, DetectionLoopContext> _runningLoops = new();

  protected override async Task ExecuteAsync(CancellationToken stoppingToken)
  {
    using IServiceScope bootScope = scopeFactory.CreateScope();
    ICameraSettingRepository cameraSettingRepository = bootScope.ServiceProvider.GetRequiredService<ICameraSettingRepository>();

    List<CameraSetting> cameraSettings = await cameraSettingRepository.GetAllAsync();

    foreach (CameraSetting cameraSetting in cameraSettings.Where(c => c.IsActive))
    {
      await StartCameraAsync(cameraSetting.Id);
    }
  }

  public Task StartCameraAsync(Guid cameraSettingId)
  {
    IServiceScope scope = scopeFactory.CreateScope();
    CancellationTokenSource cts = new CancellationTokenSource();
    CancellationToken token = cts.Token;
    IDetectionService detectionService = scope.ServiceProvider.GetRequiredService<IDetectionService>();

    Task loopTask = Task.Run(async () =>
    {
      try
      {
        await detectionService.RunDetectionLoopAsync(cameraSettingId, token);
      }
      catch (OperationCanceledException)
      {
      }
      logger.LogInformation("Detection loop stopped for camera {CameraSettingId}.", cameraSettingId);
    }, token);

    if (_runningLoops.TryAdd(cameraSettingId, new DetectionLoopContext(loopTask, cts, scope)))
    {
      return Task.CompletedTask;
    }

    logger.LogWarning("Detection loop for camera {CameraSettingId} is already running.", cameraSettingId);
    cts.Cancel();
    cts.Dispose();
    scope.Dispose();

    return Task.CompletedTask;
  }

  public bool IsRunning(Guid cameraSettingId)
  {
    return _runningLoops.ContainsKey(cameraSettingId);
  }

  public async Task StopCameraAsync(Guid cameraSettingId)
  {
    if (!_runningLoops.TryRemove(cameraSettingId, out DetectionLoopContext? runningLoop))
    {
      return;
    }

    await runningLoop.Cts.CancelAsync();

    try
    {
      await runningLoop.LoopTask;
    }
    finally
    {
      runningLoop.Cts.Dispose();
      runningLoop.Scope.Dispose();
    }
  }

  public override async Task StopAsync(CancellationToken cancellationToken)
  {
    await Task.WhenAll(_runningLoops.Keys.ToList().Select(StopCameraAsync));

    await base.StopAsync(cancellationToken);
  }
}

public record DetectionLoopContext(Task LoopTask, CancellationTokenSource Cts, IServiceScope Scope);
