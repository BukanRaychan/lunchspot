using LunchSpot.Core.DTOs.Common;

namespace LunchSpot.Core.Interfaces;

public interface ICameraFrameSource : IDisposable
{
  OperationResultDto<bool> Open(string devicePath);

  OperationResultDto<byte[]> CaptureFrame();
}
