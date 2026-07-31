using AutoMapper;
using LunchSpot.Core.DTOs.Common;
using LunchSpot.Core.DTOs.StatusDto;
using LunchSpot.Core.Interfaces;
using LunchSpot.Core.Models;

namespace LunchSpot.Application.Services;

public class StatusService(IStatusRepository statusRepository, IMapper mapper) : IStatusService
{
  public async Task<ApiResponseDto<List<StatusResponseDto>>> GetAllStatusesAsync()
  {
    List<Status> statuses = await statusRepository.GetAllAsync();
    List<StatusResponseDto> responseDtos = mapper.Map<List<StatusResponseDto>>(statuses);

    return ApiResponseDto<List<StatusResponseDto>>.SuccessResult(
      responseDtos,
      "Statuses retrieved successfully."
    );
  }

  public async Task<ApiResponseDto<StatusResponseDto>> GetStatusByIdAsync(int id)
  {
    Status? status = await statusRepository.GetById(id);
    if (status is null)
    {
      return ApiResponseDto<StatusResponseDto>.ErrorResult("Status not found.");
    }

    StatusResponseDto responseDto = mapper.Map<StatusResponseDto>(status);
    return ApiResponseDto<StatusResponseDto>.SuccessResult(
      responseDto,
      "Status retrieved successfully."
    );
  }
}
