using LunchSpot.Core.DTOs.CameraDto;
using LunchSpot.Core.DTOs.Common;

namespace LunchSpot.Core.Interfaces;

public interface ICameraDeviceProvider
{
  Task<ApiResponseDto<List<CameraDeviceDto>>> GetAvailableCamerasAsync();
}
