namespace LunchSpot.Core.Interfaces;

public interface IVideoCaptureDevice : IDisposable
{
  int? ResolveDeviceIndex(string devicePath);

  bool Open(int index);

  byte[]? ReadFrame();
}
