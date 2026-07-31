using AutoMapper;
using LunchSpot.Core.DTOs.YoloSettingDto;
using LunchSpot.Core.Models;

namespace LunchSpot.Application.MappingProfiles;

public class YoloSettingProfile : Profile
{
  public YoloSettingProfile()
  {
    CreateMap<UpdateYoloSettingDto, YoloSetting>();

    CreateMap<YoloSetting, YoloSettingResponseDto>();
  }
}
