using AutoMapper;
using LunchSpot.Core.DTOs.CameraDto;
using LunchSpot.Core.Models;

namespace LunchSpot.Application.MappingProfiles;

public class CameraSettingProfile : Profile
{
  public CameraSettingProfile()
  {
    CreateMap<CreateCameraSettingDto, CameraSetting>();

    CreateMap<UpdateCameraSettingDto, CameraSetting>();

    CreateMap<CameraSetting, CameraSettingResponseDto>();
  }
}
