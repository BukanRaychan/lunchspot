using AutoMapper;
using LunchSpot.Core.DTOs.CameraDto;
using LunchSpot.Core.DTOs.Common;
using LunchSpot.Core.Interfaces;
using LunchSpot.Core.Interfaces.Services;
using LunchSpot.Core.Models;

namespace LunchSpot.Application.Services;

public class CameraSettingService(
  ICameraSettingRepository cameraSettingRepository,
  ICanteenRepository canteenRepository,
  IDetectionOrchestrator detectionOrchestrator,
  ICameraDetectionIntervalCache cameraDetectionIntervalCache,
  IMapper mapper)
  : ICameraSettingService
{

  public async Task<ApiResponseDto<CameraSettingResponseDto>> GetCameraSettingByIdAsync(Guid id)
  {
    CameraSetting? cameraSetting = await cameraSettingRepository.GetById(id);
    if (cameraSetting is null)
    {
      return ApiResponseDto<CameraSettingResponseDto>.ErrorResult("Camera setting not found.");
    }

    CameraSettingResponseDto responseDto = mapper.Map<CameraSettingResponseDto>(cameraSetting);
    return ApiResponseDto<CameraSettingResponseDto>.SuccessResult(responseDto, "Camera setting retrieved successfully.");
  }

  public async Task<ApiResponseDto<CameraSettingResponseDto>> GetCameraSettingByCanteenIdAsync(Guid canteenId)
  {
    CameraSetting? cameraSetting = await cameraSettingRepository.GetByCanteenId(canteenId);
    if (cameraSetting is null)
    {
      return ApiResponseDto<CameraSettingResponseDto>.ErrorResult("Camera setting not found for the specified canteen.");
    }

    CameraSettingResponseDto responseDto = mapper.Map<CameraSettingResponseDto>(cameraSetting);
    return ApiResponseDto<CameraSettingResponseDto>.SuccessResult(responseDto, "Camera setting retrieved successfully.");
  }

  public async Task<ApiResponseDto<CameraSettingResponseDto>> CreateCameraSettingAsync(CreateCameraSettingDto createCameraSettingDto)
  {
    if (createCameraSettingDto.CanteenId.HasValue)
    {
      bool canteenExists = await canteenRepository.IsExist(createCameraSettingDto.CanteenId.Value);
      if (!canteenExists)
      {
        return ApiResponseDto<CameraSettingResponseDto>.ErrorResult("Canteen not found.");
      }
    }

    CameraSetting cameraSetting = mapper.Map<CameraSetting>(createCameraSettingDto);
    cameraSetting.IsActive = true;
    cameraSetting.CreatedAt = DateTime.UtcNow;

    CameraSetting createdCameraSetting = await cameraSettingRepository.CreateAsync(cameraSetting);

    cameraDetectionIntervalCache.Set(createdCameraSetting.Id, createdCameraSetting.DelayedIntervalSeconds);

    await detectionOrchestrator.StartCameraAsync(createdCameraSetting.Id);

    CameraSettingResponseDto responseDto = mapper.Map<CameraSettingResponseDto>(createdCameraSetting);
    return ApiResponseDto<CameraSettingResponseDto>.SuccessResult(responseDto, "Camera setting created successfully.");
  }

  public async Task<ApiResponseDto<CameraSettingResponseDto>> UpdateCameraSettingAsync(Guid id, UpdateCameraSettingDto updateCameraDto)
  {
    CameraSetting? existingCameraSetting = await cameraSettingRepository.GetById(id);
    if (existingCameraSetting is null)
    {
      return ApiResponseDto<CameraSettingResponseDto>.ErrorResult("Camera setting not found.");
    }

    bool wasActive = existingCameraSetting.IsActive;
    string previousDevicePath = existingCameraSetting.DevicePath;

    existingCameraSetting = mapper.Map(updateCameraDto, existingCameraSetting);

    CameraSetting? updatedCameraSetting = await cameraSettingRepository.UpdateAsync(id, existingCameraSetting);
    if (updatedCameraSetting is null)
    {
      return ApiResponseDto<CameraSettingResponseDto>.ErrorResult("Camera setting not found.");
    }

    cameraDetectionIntervalCache.Set(id, updatedCameraSetting.DelayedIntervalSeconds);

    switch (wasActive)
    {
      case true when !updatedCameraSetting.IsActive:
        await detectionOrchestrator.StopCameraAsync(id);
        break;
      case false when updatedCameraSetting.IsActive:
        await detectionOrchestrator.StartCameraAsync(id);
        break;
      case true when updatedCameraSetting.IsActive && previousDevicePath != updatedCameraSetting.DevicePath:
        await detectionOrchestrator.StopCameraAsync(id);
        await detectionOrchestrator.StartCameraAsync(id);
        break;
    }

    CameraSettingResponseDto responseDto = mapper.Map<CameraSettingResponseDto>(updatedCameraSetting);
    return ApiResponseDto<CameraSettingResponseDto>.SuccessResult(responseDto, "Camera setting updated successfully.");
  }

  public async Task<ApiResponseDto<bool>> DeleteCameraSettingAsync(Guid id)
  {
    bool exists = await cameraSettingRepository.IsExist(id);
    if (!exists)
    {
      return ApiResponseDto<bool>.ErrorResult("Camera setting not found.");
    }

    await cameraSettingRepository.DeleteAsync(id);
    cameraDetectionIntervalCache.Remove(id);
    await detectionOrchestrator.StopCameraAsync(id);

    return ApiResponseDto<bool>.SuccessResult(true, "Camera setting deleted successfully.");
  }

}
