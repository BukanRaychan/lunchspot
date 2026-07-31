using LunchSpot.Core.DTOs.CanteenDto;
using LunchSpot.Core.DTOs.Common;

namespace LunchSpot.Core.Interfaces.Services;

public interface ICanteenService
{
  Task<ApiResponseDto<CanteenResponseDto>> CreateCanteenAsync(CreateCanteenDto createCanteenDto);

  Task<ApiResponseDto<CanteenDetailsResponseDto>> GetCanteenByIdAsync(Guid id);

  Task<ApiResponseDto<PagedResponseDto<CanteenResponseDto>>> GetPagedAsync(
    PaginationQueryDto pagination
  );

  Task<ApiResponseDto<CanteenResponseDto>> UpdateCanteenAsync(
    Guid id,
    UpdateCanteenDto updateCanteenDto
  );

  Task<ApiResponseDto<bool>> DeleteCanteenAsync(Guid id);
}
