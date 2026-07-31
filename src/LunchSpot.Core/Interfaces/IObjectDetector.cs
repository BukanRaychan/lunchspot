using LunchSpot.Core.Detection;
using LunchSpot.Core.DTOs.Common;

namespace LunchSpot.Core.Interfaces;

public interface IObjectDetector
{
  OperationResultDto<DetectionResult> Detect(byte[] frameData, CancellationToken cancellationToken = default);
}
