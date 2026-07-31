using AutoMapper;
using LunchSpot.Core.DTOs.CanteenDto;
using LunchSpot.Core.DTOs.Common;
using LunchSpot.Core.Interfaces;
using LunchSpot.Core.Interfaces.Services;
using LunchSpot.Core.Models;

namespace LunchSpot.Application.Services;

public class CanteenService(ICanteenRepository canteenRepository, ICameraSettingRepository cameraSettingRepository, IDetectionOrchestrator detectionOrchestrator,  IMapper mapper) : ICanteenService
{
  
  public async Task<ApiResponseDto<CanteenResponseDto>> CreateCanteenAsync(
    CreateCanteenDto createCanteenDto
  )
  {
    Canteen canteen = mapper.Map<Canteen>(createCanteenDto);
    canteen.CreatedAt = DateTime.UtcNow;
    canteen.UpdatedAt = DateTime.UtcNow;

    Canteen createdCanteen = await canteenRepository.CreateAsync(canteen);

    CanteenResponseDto responseDto = mapper.Map<CanteenResponseDto>(createdCanteen);
    return ApiResponseDto<CanteenResponseDto>.SuccessResult(
      responseDto,
      "Canteen created successfully."
    );
  }

  public async Task<ApiResponseDto<List<CanteenResponseDto>>> GetAllCanteensAsync()
  {
    List<Canteen> canteens = await canteenRepository.GetAllAsync();

    List<CanteenResponseDto> responseDtos = mapper.Map<List<CanteenResponseDto>>(canteens);

    return ApiResponseDto<List<CanteenResponseDto>>.SuccessResult(
      responseDtos,
      "Canteens retrieved successfully."
    );
  }

  public async Task<ApiResponseDto<PagedResponseDto<CanteenResponseDto>>> GetPagedAsync(
    PaginationQueryDto paginationQueryDto
  )
  {
    PagedResponseDto<Canteen> pagedResponse = await canteenRepository.GetPagedAsync(
      paginationQueryDto
    );

    PagedResponseDto<CanteenResponseDto> pagedDto = PagedResponseDto<CanteenResponseDto>.Create(
      mapper.Map<List<CanteenResponseDto>>(pagedResponse.Data),
      pagedResponse.PageNumber,
      pagedResponse.PageSize,
      pagedResponse.TotalRecords
    );

    return ApiResponseDto<PagedResponseDto<CanteenResponseDto>>.SuccessResult(
      pagedDto,
      "Canteens retrieved successfully"
    );
  }

  public async Task<ApiResponseDto<CanteenDetailsResponseDto>> GetCanteenByIdAsync(Guid id)
  {
    Canteen? canteen = await canteenRepository.GetById(id);
    if (canteen is null)
    {
      return ApiResponseDto<CanteenDetailsResponseDto>.ErrorResult("Canteen not found.");
    }

    CanteenDetailsResponseDto responseDto = mapper.Map<CanteenDetailsResponseDto>(canteen);

    return ApiResponseDto<CanteenDetailsResponseDto>.SuccessResult(
      responseDto,
      "Canteen retrieved successfully."
    );
  }

  public async Task<ApiResponseDto<CanteenResponseDto>> UpdateCanteenAsync(
    Guid id,
    UpdateCanteenDto updateCanteenDto
  )
  {
    Canteen? existingCanteen = await canteenRepository.GetById(id);
    if (existingCanteen is null)
    {
      return ApiResponseDto<CanteenResponseDto>.ErrorResult("Canteen not found.");
    }

    existingCanteen = mapper.Map(updateCanteenDto, existingCanteen);
    existingCanteen.UpdatedAt = DateTime.UtcNow;

    Canteen? updatedCanteen = await canteenRepository.UpdateAsync(id, existingCanteen);
    if (updatedCanteen is null)
    {
      return ApiResponseDto<CanteenResponseDto>.ErrorResult("Canteen not found.");
    }

    CanteenResponseDto responseDto = mapper.Map<CanteenResponseDto>(updatedCanteen);

    return ApiResponseDto<CanteenResponseDto>.SuccessResult(
      responseDto,
      "Canteen updated successfully."
    );
  }

  public async Task<ApiResponseDto<bool>> DeleteCanteenAsync(Guid id)
  {
    bool exists = await canteenRepository.IsExist(id);
    if (!exists)
    {
      return ApiResponseDto<bool>.ErrorResult("Canteen not found.");
    }

    CameraSetting? boundCamera = await cameraSettingRepository.GetByCanteenId(id);

    await canteenRepository.DeleteAsync(id);

    if (boundCamera is not null)
    {
      await detectionOrchestrator.StopCameraAsync(boundCamera.Id);
    }

    return ApiResponseDto<bool>.SuccessResult(true, "Canteen deleted successfully.");
  }
}
