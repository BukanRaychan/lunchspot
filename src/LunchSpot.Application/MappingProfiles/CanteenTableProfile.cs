using AutoMapper;
using LunchSpot.Core.DTOs.CanteenTableDto;
using LunchSpot.Core.Models;

namespace LunchSpot.Application.MappingProfiles;

public class CanteenTableProfile : Profile
{
  public CanteenTableProfile()
  {
    CreateMap<CreateCanteenTableDto, CanteenTable>();

    CreateMap<UpdateCanteenTableDto, CanteenTable>();

    CreateMap<CanteenTable, CanteenTableResponseDto>();
  }
}
