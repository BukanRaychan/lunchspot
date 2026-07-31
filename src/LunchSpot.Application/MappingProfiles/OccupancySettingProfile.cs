using AutoMapper;
using LunchSpot.Core.DTOs.OccupancySettingDto;
using LunchSpot.Core.Models;

namespace LunchSpot.Application.MappingProfiles;

public class OccupancySettingProfile : Profile
{
    public OccupancySettingProfile()
    {
        CreateMap<UpdateOccupancySettingDto, OccupancySetting>()
            .ForMember(dest => dest.CacheDuration, opt => opt.MapFrom(src => TimeSpan.FromSeconds(src.CacheDurationSeconds)));
            
        CreateMap<OccupancySetting, OccupancySettingResponseDto>()
            .ForMember(dest => dest.CacheDurationSeconds, opt => opt.MapFrom(src => (int)src.CacheDuration.TotalSeconds));
    }
}
