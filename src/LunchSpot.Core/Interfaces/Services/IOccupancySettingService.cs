using LunchSpot.Core.DTOs.Common;
using LunchSpot.Core.DTOs.OccupancySettingDto;

namespace LunchSpot.Core.Interfaces.Services;

public interface IOccupancySettingService
{
    Task<ApiResponseDto<OccupancySettingResponseDto>> GetSettingAsync();
    Task<ApiResponseDto<OccupancySettingResponseDto>> UpdateSettingAsync(UpdateOccupancySettingDto updateOccupancySettingDto);
}
