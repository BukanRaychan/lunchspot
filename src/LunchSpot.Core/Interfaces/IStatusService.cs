using LunchSpot.Core.DTOs.Common;
using LunchSpot.Core.DTOs.StatusDto;

namespace LunchSpot.Core.Interfaces;

public interface IStatusService
{
  Task<ApiResponseDto<List<StatusResponseDto>>> GetAllStatusesAsync();
  Task<ApiResponseDto<StatusResponseDto>> GetStatusByIdAsync(int id);
}
