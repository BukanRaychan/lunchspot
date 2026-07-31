using AutoMapper;
using LunchSpot.Core.DTOs.CanteenDto;
using LunchSpot.Core.DTOs.CanteenTableDto;
using LunchSpot.Core.DTOs.StatusDto;
using LunchSpot.Core.Models;

namespace LunchSpot.Application.MappingProfiles;

public class CanteenProfile : Profile
{
  public CanteenProfile()
  {
    CreateMap<CreateCanteenDto, Canteen>();

    CreateMap<UpdateCanteenDto, Canteen>();

    CreateMap<Canteen, CanteenResponseDto>();

    CreateMap<Canteen, CanteenDetailsResponseDto>();

    CreateMap<CanteenTable, CanteenTableResponseDto>();

    CreateMap<Status, StatusResponseDto>();
  }
}
