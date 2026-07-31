using LunchSpot.Core.Detection;
using LunchSpot.Core.DTOs.Common;
using LunchSpot.Core.Interfaces;
using LunchSpot.Core.Interfaces.Services;
using LunchSpot.Core.Models;
using Microsoft.Extensions.Logging;
using OpenCvSharp;

namespace LunchSpot.Infrastructure.Services;

public class DetectionService(
  ICameraSettingRepository cameraSettingRepository,
  ICameraFrameSource cameraFrameSource,
  IObjectDetector objectDetector,
  ILatestFrameCache latestFrameCache,
  ITableOccupancyService tableOccupancyService,
  ITableStateTracker tableStateTracker,
  ICameraDetectionIntervalCache cameraDetectionIntervalCache,
  ILogger<DetectionService> logger)
  : IDetectionService
{
  public async Task RunDetectionLoopAsync(Guid cameraSettingId, CancellationToken cancellationToken)
  {
    CameraSetting? cameraSetting = await cameraSettingRepository.GetById(cameraSettingId);

    if (cameraSetting is null)
    {
      logger.LogError("CameraSetting {CameraSettingId} not found. Detection loop will not start.", cameraSettingId);
      return;
    }

    OperationResultDto<bool> openResult = cameraFrameSource.Open(cameraSetting.DevicePath);

    if (openResult.IsFailure)
    {
      logger.LogError(openResult.Exception, "Failed to open camera for {CameraSettingId} (DevicePath '{DevicePath}'): {Message}",
          cameraSettingId, cameraSetting.DevicePath, openResult.Message);
      return;
    }

    logger.LogInformation("Detection loop started for camera {CameraSettingId} ({DevicePath}).", cameraSettingId, cameraSetting.DevicePath);

    try
    {
      while (!cancellationToken.IsCancellationRequested)
      {
        await ProcessFrameAsync(cameraSetting, cancellationToken);

        int delayedIntervalSeconds = cameraDetectionIntervalCache.Get(cameraSettingId) ?? cameraSetting.DelayedIntervalSeconds;

#if DEBUG
        int delayMs = delayedIntervalSeconds * 1000;
        int elapsed = 0;
        while (elapsed < delayMs && !cancellationToken.IsCancellationRequested)
        {
          Cv2.WaitKey(50);
          elapsed += 50;
        }
#else
        await Task.Delay(TimeSpan.FromSeconds(delayedIntervalSeconds), cancellationToken);
#endif
      }
    }
    finally
    {
      cameraFrameSource.Dispose();
      latestFrameCache.Remove(cameraSettingId);

  #if DEBUG
      try
      {
        Cv2.DestroyWindow(cameraSetting.DevicePath);
      }
      catch (Exception ex)
      {
        logger.LogWarning(ex, "Failed to close debug window for camera {CameraSettingId}", cameraSettingId);
      }
  #endif
    }
  }

  private async Task ProcessFrameAsync(CameraSetting cameraSetting, CancellationToken cancellationToken)
  {
    Guid cameraSettingId = cameraSetting.Id;
    OperationResultDto<byte[]> frameResult = cameraFrameSource.CaptureFrame();

    if (frameResult.IsFailure)
    {
      logger.LogError(frameResult.Exception, "Capture failed for camera {CameraSettingId}: {Message}", cameraSettingId, frameResult.Message);
      return;
    }

    latestFrameCache.Set(cameraSettingId, frameResult.Data!);

    OperationResultDto<DetectionResult> detectResult = objectDetector.Detect(frameResult.Data!, cancellationToken);

    if (detectResult.IsFailure)
    {
      logger.LogError(detectResult.Exception, "Detection failed for camera {CameraSettingId}: {Message}", cameraSettingId, detectResult.Message);
      return;
    }

    logger.LogInformation(
        "Camera {CameraSettingId}: {PeopleCount} people detected.",
        cameraSettingId, detectResult.Data!.People.Count);

    OperationResultDto<TableOccupancyResult>? occupancyResult = null;
    if (cameraSetting.CanteenId.HasValue)
    {
      occupancyResult = await tableOccupancyService.DetectOccupancyAsync(cameraSetting.CanteenId.Value, detectResult.Data!);
      if (occupancyResult is { Success: true, Data: not null })
      {
        await tableStateTracker.ProcessOccupancyResultAsync(occupancyResult.Data);
      }
    }

#if DEBUG
    try
    {
      using Mat mat = Cv2.ImDecode(frameResult.Data!, ImreadModes.Color);

      foreach (DetectedPerson person in detectResult.Data!.People)
      {
        Cv2.Rectangle(mat,
            new Rect(person.BoundingBox.X, person.BoundingBox.Y, person.BoundingBox.Width, person.BoundingBox.Height),
            Scalar.Red, 2);
      }

      if (occupancyResult is { Success: true, Data: not null })
      {
        foreach (CanteenTable table in occupancyResult.Data.EvaluatedTables)
        {
          OpenCvSharp.Point[] pts = table.Points.OrderBy(p => p.Id).Select(p => new OpenCvSharp.Point((int)p.X, (int)p.Y)).ToArray();

          if (pts.Length <= 0)
          {
            continue;
          }

          {
            bool isOccupied = occupancyResult.Data.Occupancies.GetValueOrDefault(table.Id, false);
            Scalar color = isOccupied ? Scalar.Red : Scalar.Green;

            Cv2.Polylines(mat, [pts], true, color, 2);

            int centerX = (int)pts.Average(p => p.X);
            int centerY = (int)pts.Average(p => p.Y);
            string statusText = isOccupied ? "Occupied" : "Empty";

            Cv2.PutText(mat, $"{table.Name}: {statusText}", new OpenCvSharp.Point(centerX - 40, centerY),
              HersheyFonts.HersheySimplex, 0.5, color, 2);
          }
        }
      }

      string windowName = $"{cameraSetting.DevicePath}";
      Cv2.ImShow(windowName, mat);
      Cv2.WaitKey(1);
    }
    catch (Exception ex)
    {
      logger.LogWarning(ex, "Failed to display debug window for camera {CameraSettingId}", cameraSettingId);
    }
#endif
  }
}
