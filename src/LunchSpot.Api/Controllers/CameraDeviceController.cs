using LunchSpot.Core.DTOs.Common;
using LunchSpot.Core.DTOs.CameraDto;
using LunchSpot.Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace LunchSpot.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CameraDeviceController(
  IOpenCvCameraService cameraService,
  ICameraDeviceProvider cameraDeviceProvider,
  ILogger<CameraDeviceController> logger)
  : ControllerBase
{
  [HttpGet("calibration-frame/{cameraSettingId:guid}")]
  [Authorize]
  public async Task<IActionResult> GetCalibrationFrame(Guid cameraSettingId)
  {
    logger.LogInformation("Capturing calibration frame for camera {CameraSettingId}.", cameraSettingId);

    ApiResponseDto<CameraCaptureFrameDto> result = await cameraService.CaptureFrameAsBase64Async(cameraSettingId);

    if (!result.Success)
    {
      return BadRequest(result);
    }

    return Ok(result);
  }

  [HttpGet("available")]
  [Authorize]
  public async Task<IActionResult> GetAvailableCameras()
  {
    ApiResponseDto<List<CameraDeviceDto>> result = await cameraDeviceProvider.GetAvailableCamerasAsync();
    if (!result.Success)
    {
      return BadRequest(result);
    }
    return Ok(result);
  }
}
