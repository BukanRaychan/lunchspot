using LunchSpot.Core.DTOs.CameraDto;
using LunchSpot.Core.DTOs.Common;
using LunchSpot.Core.Interfaces;
using LunchSpot.Core.Models;
using SkiaSharp;

namespace LunchSpot.Infrastructure.Services;

public class OpenCvCameraService(
  ILatestFrameCache latestFrameCache,
  ICameraSettingRepository cameraSettingRepository,
  ICameraFrameSource cameraFrameSource,
  IDetectionOrchestrator detectionOrchestrator)
  : IOpenCvCameraService
{
  private static readonly TimeSpan _cacheWaitPollInterval = TimeSpan.FromMilliseconds(200);
  private static readonly TimeSpan _cacheWaitTimeout = TimeSpan.FromSeconds(3);

  public async Task<ApiResponseDto<CameraCaptureFrameDto>> CaptureFrameAsBase64Async(Guid cameraSettingId, CancellationToken cancellationToken = default)
  {
    byte[] frameBytes;

    if (latestFrameCache.TryGet(cameraSettingId, out byte[]? cachedFrame))
    {
      frameBytes = cachedFrame!;
    }
    else if (detectionOrchestrator.IsRunning(cameraSettingId))
    {
      byte[]? waitedFrame = await WaitForCachedFrameAsync(cameraSettingId, cancellationToken);

      if (waitedFrame is null)
      {
        return ApiResponseDto<CameraCaptureFrameDto>.ErrorResult("Camera is starting up. Please try again shortly.");
      }

      frameBytes = waitedFrame;
    }
    else
    {
      OperationResultDto<byte[]> fallbackResult = await CaptureFromDeviceAsync(cameraSettingId);

      if (fallbackResult.IsFailure)
      {
        return ApiResponseDto<CameraCaptureFrameDto>.ErrorResult(fallbackResult.Message);
      }

      frameBytes = fallbackResult.Data!;
    }

    SKImageInfo imageInfo;
    try
    {
      imageInfo = SKBitmap.DecodeBounds(frameBytes);
    }
    catch (Exception)
    {
      return ApiResponseDto<CameraCaptureFrameDto>.ErrorResult("Failed to decode captured frame.");
    }

    if (imageInfo.Width == 0 || imageInfo.Height == 0)
    {
      return ApiResponseDto<CameraCaptureFrameDto>.ErrorResult("Failed to decode captured frame.");
    }

    string base64String = Convert.ToBase64String(frameBytes);

    CameraCaptureFrameDto frameDto = new CameraCaptureFrameDto
    {
      Image = $"data:image/jpeg;base64,{base64String}",
      Width = imageInfo.Width,
      Height = imageInfo.Height
    };

    return ApiResponseDto<CameraCaptureFrameDto>.SuccessResult(frameDto, "Frame captured successfully.");
  }

  private async Task<byte[]?> WaitForCachedFrameAsync(Guid cameraSettingId, CancellationToken cancellationToken)
  {
    DateTime deadline = DateTime.UtcNow + _cacheWaitTimeout;

    while (DateTime.UtcNow < deadline)
    {
      await Task.Delay(_cacheWaitPollInterval, cancellationToken);

      if (latestFrameCache.TryGet(cameraSettingId, out byte[]? cachedFrame))
      {
        return cachedFrame;
      }
    }

    return null;
  }

  private async Task<OperationResultDto<byte[]>> CaptureFromDeviceAsync(Guid cameraSettingId)
  {
    CameraSetting? cameraSetting = await cameraSettingRepository.GetById(cameraSettingId);

    if (cameraSetting is null)
    {
      return OperationResultDto<byte[]>.ErrorResult("Camera setting not found.");
    }

    try
    {
      OperationResultDto<bool> openResult = cameraFrameSource.Open(cameraSetting.DevicePath);

      return openResult.IsFailure ? OperationResultDto<byte[]>.ErrorResult(openResult.Message, exception: openResult.Exception) : cameraFrameSource.CaptureFrame();
    }
    finally
    {
      cameraFrameSource.Dispose();
    }
  }
}
