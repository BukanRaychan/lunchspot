using LunchSpot.Core.DTOs.CameraDto;
using LunchSpot.Core.DTOs.Common;

namespace LunchSpot.Core.Interfaces;

public interface IOpenCvCameraService
{
    Task<ApiResponseDto<CameraCaptureFrameDto>> CaptureFrameAsBase64Async(Guid cameraSettingId, CancellationToken cancellationToken = default);
}
