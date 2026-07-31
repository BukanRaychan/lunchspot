using AutoMapper;
using LunchSpot.Core.DTOs.Common;
using LunchSpot.Core.DTOs.YoloSettingDto;
using LunchSpot.Core.Interfaces;
using LunchSpot.Core.Interfaces.Services;
using LunchSpot.Core.Models;

namespace LunchSpot.Application.Services;

public class YoloSettingService(
  IYoloSettingRepository yoloSettingRepository,
  IYoloSettingCache yoloSettingCache,
  IMapper mapper)
  : IYoloSettingService
{
  public async Task<ApiResponseDto<YoloSettingResponseDto>> GetSettingAsync()
  {
    YoloSetting setting = await yoloSettingRepository.GetSettingAsync();

    YoloSettingResponseDto responseDto = mapper.Map<YoloSettingResponseDto>(setting);

    return ApiResponseDto<YoloSettingResponseDto>.SuccessResult(responseDto, "YOLO setting retrieved successfully.");
  }

  public async Task<ApiResponseDto<YoloSettingResponseDto>> UpdateSettingAsync(UpdateYoloSettingDto updateYoloSettingDto)
  {
    YoloSetting setting = mapper.Map<YoloSetting>(updateYoloSettingDto);

    YoloSetting updated = await yoloSettingRepository.UpdateSettingAsync(setting);

    yoloSettingCache.Set(updated);

    YoloSettingResponseDto responseDto = mapper.Map<YoloSettingResponseDto>(updated);

    return ApiResponseDto<YoloSettingResponseDto>.SuccessResult(responseDto, "YOLO setting updated successfully.");
  }
}
