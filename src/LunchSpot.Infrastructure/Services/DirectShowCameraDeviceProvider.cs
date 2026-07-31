using LunchSpot.Core.DTOs.CameraDto;
using LunchSpot.Core.DTOs.Common;
using LunchSpot.Core.Interfaces;
using LunchSpot.Core.Models;

namespace LunchSpot.Infrastructure.Services;

public class DirectShowCameraDeviceProvider(
  ICameraDeviceEnumerator enumerator,
  ICameraSettingRepository cameraSettingRepository)
  : ICameraDeviceProvider
{
  public async Task<ApiResponseDto<List<CameraDeviceDto>>> GetAvailableCamerasAsync()
  {
    try
    {
      List<CameraDeviceDto> cameras = enumerator.Enumerate();
      if(cameras.Count == 0)
      {
        return ApiResponseDto<List<CameraDeviceDto>>.SuccessResult(cameras, "No cameras found");
      }

      List<CameraSetting> cameraSettings = await cameraSettingRepository.GetAllAsync();
      HashSet<string> usedDevicePaths = cameraSettings.Select(c => c.DevicePath).ToHashSet();

      List<CameraDeviceDto> availableCameras = cameras.Where(c => !usedDevicePaths.Contains(c.DevicePath)).ToList();
      string message = availableCameras.Count == 0 ? "All cameras are already in use" : "Get available cameras successfully";

      return ApiResponseDto<List<CameraDeviceDto>>.SuccessResult(availableCameras, message);
    }
    catch (Exception ex)
    {
      return ApiResponseDto<List<CameraDeviceDto>>.ErrorResult(
          "Failed to enumerate available cameras.", [ex.Message]);
    }
  }
}
