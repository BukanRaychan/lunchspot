using AutoMapper;
using LunchSpot.Application.Utils;
using LunchSpot.Core.DTOs.CanteenTableDto;
using LunchSpot.Core.DTOs.Common;
using LunchSpot.Core.Enums;
using LunchSpot.Core.Interfaces;
using LunchSpot.Core.Interfaces.Services;
using LunchSpot.Core.Models;

namespace LunchSpot.Application.Services;

public class CanteenTableService(
  ICanteenTableRepository canteenTableRepository,
  ICanteenRepository canteenRepository,
  IMapper mapper,
  ITableOccupancyService tableOccupancyService)
  : ICanteenTableService
{
  public async Task<ApiResponseDto<CanteenTableResponseDto>> CreateCanteenTableAsync(CreateCanteenTableDto createCanteenTableDto)
  {
    bool canteenExists = await canteenRepository.IsExist(createCanteenTableDto.CanteenId);
    if (!canteenExists)
    {
      return ApiResponseDto<CanteenTableResponseDto>.ErrorResult("Canteen not found.");
    }

    CanteenTable canteenTable = mapper.Map<CanteenTable>(createCanteenTableDto);
 
    canteenTable.InterfacePositionX = null;
    canteenTable.InterfacePositionY = null;
    canteenTable.NSidedPolygon = 4;
    canteenTable.ContainerAreaWidth = 120;
    canteenTable.ContainerAreaHeight = 120;
    canteenTable.StatusId = (int)StatusEnum.Available;
    canteenTable.UpdatedAt = DateTime.UtcNow;
    
    CanteenTable createdTable = await canteenTableRepository.CreateAsync(canteenTable);
    
    tableOccupancyService.InvalidateTableCache(createdTable.CanteenId);

    CanteenTableResponseDto responseDto = mapper.Map<CanteenTableResponseDto>(createdTable);
    return ApiResponseDto<CanteenTableResponseDto>.SuccessResult(responseDto, "Canteen table created successfully.");
  }

  public async Task<ApiResponseDto<CanteenTableResponseDto>> GetByIdAsync(Guid id)
  {
    CanteenTable? table = await canteenTableRepository.GetById(id);
    if (table == null)
    {
      return ApiResponseDto<CanteenTableResponseDto>.ErrorResult("Canteen table not found.");
    }
    CanteenTableResponseDto responseDto = mapper.Map<CanteenTableResponseDto>(table);
    return ApiResponseDto<CanteenTableResponseDto>.SuccessResult(responseDto, "Canteen table retrieved successfully.");
  }

  public async Task<ApiResponseDto<PagedResponseDto<CanteenTableResponseDto>>> GetPagedAsync(PaginationQueryDto pagination)
  {
    PagedResponseDto<CanteenTable> pagedResponse = await canteenTableRepository.GetPagedAsync(pagination);
    PagedResponseDto<CanteenTableResponseDto> pagedDto = PagedResponseDto<CanteenTableResponseDto>.Create(
      mapper.Map<List<CanteenTableResponseDto>>(pagedResponse.Data),
      pagedResponse.PageNumber,
      pagedResponse.PageSize,
      pagedResponse.TotalRecords
    );
    return ApiResponseDto<PagedResponseDto<CanteenTableResponseDto>>.SuccessResult(pagedDto, "Canteen tables retrieved successfully.");
  }

  public async Task<ApiResponseDto<PagedResponseDto<CanteenTableResponseDto>>> GetByCanteenIdAsync(Guid canteenId)
  {
    PagedResponseDto<CanteenTable> pagedResponse = await canteenTableRepository.GetByCanteenId(canteenId);
    PagedResponseDto<CanteenTableResponseDto> pagedDto = PagedResponseDto<CanteenTableResponseDto>.Create(
      mapper.Map<List<CanteenTableResponseDto>>(pagedResponse.Data),
      pagedResponse.PageNumber,
      pagedResponse.PageSize,
      pagedResponse.TotalRecords
    );
    return ApiResponseDto<PagedResponseDto<CanteenTableResponseDto>>.SuccessResult(pagedDto, "Canteen tables retrieved successfully.");
  }

  public async Task<ApiResponseDto<CanteenTableResponseDto>> UpdateCanteenTableAsync(Guid id, UpdateCanteenTableDto updateCanteenTableDto)
  {
    CanteenTable? existingTable = await canteenTableRepository.GetById(id);
    if (existingTable == null)
    {
      return ApiResponseDto<CanteenTableResponseDto>.ErrorResult("Canteen table not found.");
    }

    mapper.Map(updateCanteenTableDto, existingTable);
    existingTable.UpdatedAt = DateTime.UtcNow;

    CanteenTable? updatedTable = await canteenTableRepository.UpdateAsync(id, existingTable);
    if (updatedTable == null)
    {
      return ApiResponseDto<CanteenTableResponseDto>.ErrorResult("Canteen table not found.");
    }
    
    tableOccupancyService.InvalidateTableCache(updatedTable.CanteenId);

    CanteenTableResponseDto responseDto = mapper.Map<CanteenTableResponseDto>(updatedTable);
    return ApiResponseDto<CanteenTableResponseDto>.SuccessResult(responseDto, "Canteen table updated successfully.");
  }

  public async Task<ApiResponseDto<CanteenTableResponseDto>> UpdateCanteenTableInterfaceAsync(Guid id, UpdateCanteenTableInterfaceDto updateCanteenTableInterfaceDto)
  {
    CanteenTable? existingTable = await canteenTableRepository.GetById(id);
    if (existingTable == null)
    {
      return ApiResponseDto<CanteenTableResponseDto>.ErrorResult("Canteen table not found.");
    }

    CanteenTable candidate = new CanteenTable
    {
      InterfacePositionX = updateCanteenTableInterfaceDto.InterfacePositionX,
      InterfacePositionY = updateCanteenTableInterfaceDto.InterfacePositionY,
      ContainerAreaWidth = updateCanteenTableInterfaceDto.ContainerAreaWidth,
      ContainerAreaHeight = updateCanteenTableInterfaceDto.ContainerAreaHeight
    };

    List<CanteenTable> siblingTables = await canteenTableRepository.GetListByCanteenIdAsync(existingTable.CanteenId);
    bool overlapsAnotherTable = siblingTables.Any(other => other.Id != id && TableOverlapChecker.Overlaps(candidate, other));

    if (overlapsAnotherTable)
    {
      return ApiResponseDto<CanteenTableResponseDto>.ErrorResult("This placement overlaps with another table.");
    }

    existingTable.InterfacePositionX = updateCanteenTableInterfaceDto.InterfacePositionX;
    existingTable.InterfacePositionY = updateCanteenTableInterfaceDto.InterfacePositionY;
    existingTable.NSidedPolygon = updateCanteenTableInterfaceDto.NSidedPolygon;
    existingTable.ContainerAreaWidth = updateCanteenTableInterfaceDto.ContainerAreaWidth;
    existingTable.ContainerAreaHeight = updateCanteenTableInterfaceDto.ContainerAreaHeight;
    existingTable.UpdatedAt = DateTime.UtcNow;

    CanteenTable? updatedTable = await canteenTableRepository.UpdateAsync(id, existingTable);
    if (updatedTable == null)
    {
      return ApiResponseDto<CanteenTableResponseDto>.ErrorResult("Canteen table not found.");
    }
    CanteenTableResponseDto responseDto = mapper.Map<CanteenTableResponseDto>(updatedTable);
    return ApiResponseDto<CanteenTableResponseDto>.SuccessResult(responseDto, "Canteen table interface updated successfully.");
  }

  public async Task<ApiResponseDto<bool>> DeleteCanteenTableAsync(Guid id)
  {
    CanteenTable? existingTable = await canteenTableRepository.GetById(id);
    if (existingTable == null)
    {
      return ApiResponseDto<bool>.ErrorResult("Canteen table not found.");
    }

    await canteenTableRepository.DeleteAsync(id);
    
    tableOccupancyService.InvalidateTableCache(existingTable.CanteenId);

    return ApiResponseDto<bool>.SuccessResult(true, "Canteen table deleted successfully.");
  }
}
