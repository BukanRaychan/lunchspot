using LunchSpot.Core.DTOs.CameraDto;
using LunchSpot.Core.DTOs.Common;

namespace LunchSpot.Core.Interfaces.Services;

public interface ICameraSettingService
{
  Task<ApiResponseDto<CameraSettingResponseDto>> GetCameraSettingByIdAsync(Guid id);
  Task<ApiResponseDto<CameraSettingResponseDto>> GetCameraSettingByCanteenIdAsync(Guid canteenId);
  Task<ApiResponseDto<CameraSettingResponseDto>> CreateCameraSettingAsync(CreateCameraSettingDto createCameraSettingDto);

  Task<ApiResponseDto<CameraSettingResponseDto>> UpdateCameraSettingAsync(Guid id, UpdateCameraSettingDto updateCameraDto);

  Task<ApiResponseDto<bool>> DeleteCameraSettingAsync(Guid id);

}
