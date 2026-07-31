using LunchSpot.Core.DTOs.CameraDto;

namespace LunchSpot.Core.Interfaces;

public interface ICameraDeviceEnumerator
{
  List<CameraDeviceDto> Enumerate();
}
