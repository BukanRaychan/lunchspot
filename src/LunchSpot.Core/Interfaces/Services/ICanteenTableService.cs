using LunchSpot.Core.DTOs.CanteenTableDto;
using LunchSpot.Core.DTOs.Common;

namespace LunchSpot.Core.Interfaces.Services;

public interface ICanteenTableService
{
  Task<ApiResponseDto<CanteenTableResponseDto>> CreateCanteenTableAsync(CreateCanteenTableDto createCanteenTableDto);
  Task<ApiResponseDto<CanteenTableResponseDto>> GetByIdAsync(Guid id);
  Task<ApiResponseDto<PagedResponseDto<CanteenTableResponseDto>>> GetPagedAsync(PaginationQueryDto pagination);
  Task<ApiResponseDto<PagedResponseDto<CanteenTableResponseDto>>> GetByCanteenIdAsync(Guid canteenId);
  Task<ApiResponseDto<CanteenTableResponseDto>> UpdateCanteenTableAsync(Guid id, UpdateCanteenTableDto updateCanteenTableDto);
  Task<ApiResponseDto<CanteenTableResponseDto>> UpdateCanteenTableInterfaceAsync(Guid id, UpdateCanteenTableInterfaceDto updateCanteenTableInterfaceDto);
  Task<ApiResponseDto<bool>> DeleteCanteenTableAsync(Guid id);
}
