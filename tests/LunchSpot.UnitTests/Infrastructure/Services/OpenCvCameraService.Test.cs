using LunchSpot.Core.DTOs.CameraDto;
using LunchSpot.Core.DTOs.Common;
using LunchSpot.Core.Interfaces;
using LunchSpot.Core.Models;
using LunchSpot.Infrastructure.Services;
using NSubstitute;
using NUnit.Framework;
using SkiaSharp;

namespace LunchSpot.UnitTests.Infrastructure.Services;

[TestFixture]
public class OpenCvCameraServiceTest
{
  private ILatestFrameCache _latestFrameCache = null!;
  private ICameraSettingRepository _cameraSettingRepository = null!;
  private ICameraFrameSource _cameraFrameSource = null!;
  private IDetectionOrchestrator _detectionOrchestrator = null!;
  private OpenCvCameraService _sut = null!;

  [SetUp]
  public void SetUp()
  {
    _latestFrameCache = Substitute.For<ILatestFrameCache>();
    _cameraSettingRepository = Substitute.For<ICameraSettingRepository>();
    _cameraFrameSource = Substitute.For<ICameraFrameSource>();
    _detectionOrchestrator = Substitute.For<IDetectionOrchestrator>();
    _sut = new OpenCvCameraService(_latestFrameCache, _cameraSettingRepository, _cameraFrameSource, _detectionOrchestrator);
  }

  [TearDown]
  public void TearDown()
  {
    _cameraFrameSource.Dispose();
  }

  private static byte[] CreateBlankJpeg()
  {
    using SKBitmap bitmap = new SKBitmap(64, 48);

    using (SKCanvas canvas = new SKCanvas(bitmap))
    {
      canvas.Clear(SKColors.White);
    }

    using SKImage image = SKImage.FromBitmap(bitmap);
    using SKData data = image.Encode(SKEncodedImageFormat.Jpeg, 90);

    return data.ToArray();
  }

  [Test]
  public async Task CaptureFrameAsBase64Async_CameraIsActivelyMonitored_ReturnsCachedFrameWithoutOpeningTheDevice()
  {
    // Arrange
    Guid cameraSettingId = Guid.NewGuid();
    byte[] cachedFrame = CreateBlankJpeg();
    _latestFrameCache.TryGet(cameraSettingId, out Arg.Any<byte[]?>()).Returns(callInfo =>
    {
      callInfo[1] = cachedFrame;
      return true;
    });

    // Act
    ApiResponseDto<CameraCaptureFrameDto> result = await _sut.CaptureFrameAsBase64Async(cameraSettingId);

    Assert.Multiple(() =>
    {
      // Assert
      Assert.That(result.Success, Is.True);
      Assert.That(result.Data!.Width, Is.EqualTo(64));
      Assert.That(result.Data.Height, Is.EqualTo(48));
    });
    await _cameraSettingRepository.DidNotReceive().GetById(Arg.Any<Guid>());
    _cameraFrameSource.DidNotReceive().Open(Arg.Any<string>());
  }

  [Test]
  public async Task CaptureFrameAsBase64Async_CacheEmptyButDetectionLoopIsRunning_WaitsForCacheInsteadOfOpeningTheDevice()
  {
    // Arrange — simulates a camera whose loop just started: the cache misses once,
    Guid cameraSettingId = Guid.NewGuid();
    byte[] cachedFrame = CreateBlankJpeg();
    int callCount = 0;

    _latestFrameCache.TryGet(cameraSettingId, out Arg.Any<byte[]?>()).Returns(callInfo =>
    {
      callCount++;
      if (callCount < 2)
      {
        return false;
      }
      callInfo[1] = cachedFrame;
      return true;
    });
    _detectionOrchestrator.IsRunning(cameraSettingId).Returns(true);

    // Act
    ApiResponseDto<CameraCaptureFrameDto> result = await _sut.CaptureFrameAsBase64Async(cameraSettingId);

    // Assert
    Assert.That(result.Success, Is.True);
    _cameraFrameSource.DidNotReceive().Open(Arg.Any<string>());
    _cameraFrameSource.DidNotReceive().CaptureFrame();
  }

  [Test]
  public async Task CaptureFrameAsBase64Async_CacheNeverPopulatesWhileLoopIsRunning_ReturnsErrorAfterTimeout()
  {
    // Arrange
    Guid cameraSettingId = Guid.NewGuid();
    _latestFrameCache.TryGet(cameraSettingId, out Arg.Any<byte[]?>()).Returns(false);
    _detectionOrchestrator.IsRunning(cameraSettingId).Returns(true);

    // Act
    ApiResponseDto<CameraCaptureFrameDto> result = await _sut.CaptureFrameAsBase64Async(cameraSettingId);

    // Assert
    Assert.That(result.Success, Is.False);
    _cameraFrameSource.DidNotReceive().Open(Arg.Any<string>());
  }

  [Test]
  public async Task CaptureFrameAsBase64Async_CameraNotMonitoredAndCameraSettingDoesNotExist_ReturnsError()
  {
    // Arrange
    Guid cameraSettingId = Guid.NewGuid();
    _latestFrameCache.TryGet(cameraSettingId, out Arg.Any<byte[]?>()).Returns(false);
    _cameraSettingRepository.GetById(cameraSettingId).Returns((CameraSetting?)null);

    // Act
    ApiResponseDto<CameraCaptureFrameDto> result = await _sut.CaptureFrameAsBase64Async(cameraSettingId);

    // Assert
    Assert.That(result.Success, Is.False);
  }

  [Test]
  public async Task CaptureFrameAsBase64Async_CameraNotMonitoredAndOpenAsyncFails_ReturnsError()
  {
    // Arrange
    Guid cameraSettingId = Guid.NewGuid();
    CameraSetting cameraSetting = new CameraSetting { Id = cameraSettingId, DevicePath = "some-path" };
    _latestFrameCache.TryGet(cameraSettingId, out Arg.Any<byte[]?>()).Returns(false);
    _cameraSettingRepository.GetById(cameraSettingId).Returns(cameraSetting);
    _cameraFrameSource.Open(cameraSetting.DevicePath)
        .Returns(OperationResultDto<bool>.ErrorResult("Could not open the camera device."));

    // Act
    ApiResponseDto<CameraCaptureFrameDto> result = await _sut.CaptureFrameAsBase64Async(cameraSettingId);

    // Assert
    Assert.That(result.Success, Is.False);
    _cameraFrameSource.Received(1).Dispose();
  }

  [Test]
  public async Task CaptureFrameAsBase64Async_CameraNotMonitoredAndCaptureFails_ReturnsError()
  {
    // Arrange
    Guid cameraSettingId = Guid.NewGuid();
    CameraSetting cameraSetting = new CameraSetting { Id = cameraSettingId, DevicePath = "some-path" };
    _latestFrameCache.TryGet(cameraSettingId, out Arg.Any<byte[]?>()).Returns(false);
    _cameraSettingRepository.GetById(cameraSettingId).Returns(cameraSetting);
    _cameraFrameSource.Open(cameraSetting.DevicePath)
        .Returns(OperationResultDto<bool>.SuccessResult(true));
    _cameraFrameSource.CaptureFrame()
        .Returns(OperationResultDto<byte[]>.ErrorResult("Captured frame was empty."));

    // Act
    ApiResponseDto<CameraCaptureFrameDto> result = await _sut.CaptureFrameAsBase64Async(cameraSettingId);

    // Assert
    Assert.That(result.Success, Is.False);
    _cameraFrameSource.Received(1).Dispose();
  }

  [Test]
  public async Task CaptureFrameAsBase64Async_CameraNotMonitoredAndCaptureSucceeds_ReturnsSuccessAndDisposesTheFrameSource()
  {
    // Arrange
    Guid cameraSettingId = Guid.NewGuid();
    CameraSetting cameraSetting = new CameraSetting { Id = cameraSettingId, DevicePath = "some-path" };
    byte[] capturedFrame = CreateBlankJpeg();
    _latestFrameCache.TryGet(cameraSettingId, out Arg.Any<byte[]?>()).Returns(false);
    _cameraSettingRepository.GetById(cameraSettingId).Returns(cameraSetting);
    _cameraFrameSource.Open(cameraSetting.DevicePath)
        .Returns(OperationResultDto<bool>.SuccessResult(true));
    _cameraFrameSource.CaptureFrame()
        .Returns(OperationResultDto<byte[]>.SuccessResult(capturedFrame));

    // Act
    ApiResponseDto<CameraCaptureFrameDto> result = await _sut.CaptureFrameAsBase64Async(cameraSettingId);

    Assert.Multiple(() =>
    {
      // Assert
      Assert.That(result.Success, Is.True);
      Assert.That(result.Data!.Image, Does.StartWith("data:image/jpeg;base64,"));
    });
    _cameraFrameSource.Received(1).Dispose();
  }

  [Test]
  public async Task CaptureFrameAsBase64Async_FrameDataIsNotAValidImage_ReturnsError()
  {
    // Arrange
    Guid cameraSettingId = Guid.NewGuid();
    byte[] corruptData = [0, 1, 2, 3, 4];
    _latestFrameCache.TryGet(cameraSettingId, out Arg.Any<byte[]?>()).Returns(callInfo =>
    {
      callInfo[1] = corruptData;
      return true;
    });

    // Act
    ApiResponseDto<CameraCaptureFrameDto> result = await _sut.CaptureFrameAsBase64Async(cameraSettingId);

    Assert.Multiple(() =>
    {
      // Assert
      Assert.That(result.Success, Is.False);
      Assert.That(result.Message, Does.Contain("decode"));
    });
  }
}
