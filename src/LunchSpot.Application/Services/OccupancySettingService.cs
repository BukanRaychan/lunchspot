using AutoMapper;
using LunchSpot.Core.DTOs.Common;
using LunchSpot.Core.DTOs.OccupancySettingDto;
using LunchSpot.Core.Interfaces;
using LunchSpot.Core.Interfaces.Services;
using LunchSpot.Core.Models;

namespace LunchSpot.Application.Services;

public class OccupancySettingService(
  IOccupancySettingRepository occupancySettingRepository,
  IMapper mapper,
  ITableOccupancyService tableOccupancyService,
  ITableStateTracker tableStateTracker)
  : IOccupancySettingService
{
  public async Task<ApiResponseDto<OccupancySettingResponseDto>> GetSettingAsync()
    {
        OccupancySetting setting = await occupancySettingRepository.GetAsync();

        OccupancySettingResponseDto responseDto = mapper.Map<OccupancySettingResponseDto>(setting);
        
        return ApiResponseDto<OccupancySettingResponseDto>.SuccessResult(responseDto, "Occupancy setting retrieved successfully.");
    }

    public async Task<ApiResponseDto<OccupancySettingResponseDto>> UpdateSettingAsync(UpdateOccupancySettingDto updateOccupancySettingDto)
    {
        OccupancySetting setting = mapper.Map<OccupancySetting>(updateOccupancySettingDto);
        OccupancySetting updated = await occupancySettingRepository.UpdateAsync(setting);
        
        tableOccupancyService.InvalidateSettingCache();
        tableStateTracker.InvalidateSettingCache();

        OccupancySettingResponseDto responseDto = mapper.Map<OccupancySettingResponseDto>(updated);
        
        return ApiResponseDto<OccupancySettingResponseDto>.SuccessResult(responseDto, "Occupancy setting updated successfully.");
    }
}
