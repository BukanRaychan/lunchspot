using LunchSpot.Core.DTOs.Common;
using LunchSpot.Core.Interfaces;

namespace LunchSpot.Infrastructure.Services;

public class OpenCvCameraFrameSource(IVideoCaptureDevice device) : ICameraFrameSource
{
  public OperationResultDto<bool> Open(string devicePath)
  {
    try
    {
      int? index = device.ResolveDeviceIndex(devicePath);

      if (index is null)
      {
        return OperationResultDto<bool>.ErrorResult(
            $"Camera device not found for DevicePath '{devicePath}'. It may have been unplugged.");
      }

      if (!device.Open(index.Value))
      {
        return OperationResultDto<bool>.ErrorResult(
            $"Could not open camera device at index {index} (DevicePath '{devicePath}').");
      }

      return OperationResultDto<bool>.SuccessResult(true);
    }
    catch (Exception ex)
    {
      return OperationResultDto<bool>.ErrorResult(
          $"Failed to open camera (DevicePath '{devicePath}').", exception: ex);
    }
  }

  public OperationResultDto<byte[]> CaptureFrame()
  {
    try
    {
      byte[]? frame = device.ReadFrame();

      return frame is null ? OperationResultDto<byte[]>.ErrorResult("Captured frame was empty or camera is not open.") : OperationResultDto<byte[]>.SuccessResult(frame);
    }
    catch (Exception ex)
    {
      return OperationResultDto<byte[]>.ErrorResult("Failed to capture frame.", exception: ex);
    }
  }

  public void Dispose()
  {
    device.Dispose();
    GC.SuppressFinalize(this);
  }
}
