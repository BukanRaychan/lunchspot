using DirectShowLib;
using LunchSpot.Core.Interfaces;
using OpenCvSharp;

namespace LunchSpot.Infrastructure.Services;

public class OpenCvVideoCaptureDevice : IVideoCaptureDevice
{
  private VideoCapture? _capture;

  public int? ResolveDeviceIndex(string devicePath)
  {
    DsDevice[] devices = DsDevice.GetDevicesOfCat(FilterCategory.VideoInputDevice);

    for (int i = 0; i < devices.Length; i++)
    {
      using (devices[i])
      {
        if (devices[i].DevicePath == devicePath)
        {
          return i;
        }
      }
    }

    return null;
  }

  public bool Open(int index)
  {
    _capture = new VideoCapture(index, VideoCaptureAPIs.DSHOW);
    _capture.Set(VideoCaptureProperties.FrameWidth, 1280);
    _capture.Set(VideoCaptureProperties.FrameHeight, 720);

    return _capture.IsOpened();
  }

  public byte[]? ReadFrame()
  {
    if (_capture is null)
    {
      return null;
    }

    using Mat frame = new Mat();
    _capture.Read(frame);

    if (frame.Empty())
    {
      return null;
    }

    Cv2.Resize(frame, frame, new Size(1280, 720));

    return frame.ToBytes(".jpg");
  }

  public void Dispose()
  {
    GC.SuppressFinalize(this);
    _capture?.Dispose();
  }
}
