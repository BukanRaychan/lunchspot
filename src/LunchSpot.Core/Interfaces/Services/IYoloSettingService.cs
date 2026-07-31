using LunchSpot.Core.DTOs.Common;
using LunchSpot.Core.DTOs.YoloSettingDto;

namespace LunchSpot.Core.Interfaces.Services;

public interface IYoloSettingService
{
  Task<ApiResponseDto<YoloSettingResponseDto>> GetSettingAsync();

  Task<ApiResponseDto<YoloSettingResponseDto>> UpdateSettingAsync(UpdateYoloSettingDto updateYoloSettingDto);
}
