using AutoMapper;
using LunchSpot.Core.DTOs.PointDto;
using LunchSpot.Core.Models;

namespace LunchSpot.Application.MappingProfiles;

public class PointProfile : Profile
{
  public PointProfile()
  {
    CreateMap<Point, PointResponseDto>();

    CreateMap<CreatePointDto, Point>();

    CreateMap<UpdatePointDto, Point>();
  }
}