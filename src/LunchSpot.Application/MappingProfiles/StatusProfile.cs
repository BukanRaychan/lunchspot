using AutoMapper;
using LunchSpot.Core.DTOs.StatusDto;
using LunchSpot.Core.Models;

namespace LunchSpot.Application.MappingProfiles;

public class StatusProfile : Profile
{
  public StatusProfile()
  {
    CreateMap<Status, StatusResponseDto>();
  }
}