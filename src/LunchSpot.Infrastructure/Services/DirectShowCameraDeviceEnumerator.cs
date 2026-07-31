using DirectShowLib;
using LunchSpot.Core.DTOs.CameraDto;
using LunchSpot.Core.Interfaces;

namespace LunchSpot.Infrastructure.Services;

public class DirectShowCameraDeviceEnumerator : ICameraDeviceEnumerator
{
  public List<CameraDeviceDto> Enumerate()
  {
    List<CameraDeviceDto> cameras = [];
    DsDevice[] devices = DsDevice.GetDevicesOfCat(FilterCategory.VideoInputDevice);

    foreach (DsDevice device in devices)
    {
      using (device)
      {
        cameras.Add(new CameraDeviceDto
        {
          DeviceName = device.Name,
          DevicePath = device.DevicePath
        });
      }
    }

    return cameras;
  }
}
