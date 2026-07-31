using LunchSpot.Core.DTOs.Common;
using LunchSpot.Core.Interfaces;
using LunchSpot.Infrastructure.Services;
using NSubstitute;
using NUnit.Framework;

namespace LunchSpot.UnitTests.Infrastructure.Services;

[TestFixture]
public class OpenCvCameraFrameSourceTest
{
  private IVideoCaptureDevice _device = null!;
  private OpenCvCameraFrameSource _sut = null!;

  [SetUp]
  public void SetUp()
  {
    _device = Substitute.For<IVideoCaptureDevice>();
    _sut = new OpenCvCameraFrameSource(_device);
  }

  [TearDown]
  public void TearDown()
  {
    _sut.Dispose();
    _device.Dispose();
  }

  [Test]
  public void OpenAsync_DeviceNotFound_ReturnsError()
  {
    // Arrange
    _device.ResolveDeviceIndex("some-path").Returns((int?)null);

    // Act
    OperationResultDto<bool> result = _sut.Open("some-path");

    // Assert
    Assert.That(result.IsFailure, Is.True);
  }

  [Test]
  public void OpenAsync_DeviceNotFound_DoesNotAttemptToOpen()
  {
    // Arrange
    _device.ResolveDeviceIndex("some-path").Returns((int?)null);

    // Act
    _sut.Open("some-path");

    // Assert
    _device.DidNotReceive().Open(Arg.Any<int>());
  }

  [Test]
  public void OpenAsync_DeviceFailsToOpen_ReturnsError()
  {
    // Arrange
    _device.ResolveDeviceIndex("some-path").Returns(2);
    _device.Open(2).Returns(false);

    // Act
    OperationResultDto<bool> result = _sut.Open("some-path");

    // Assert
    Assert.That(result.IsFailure, Is.True);
  }

  [Test]
  public void OpenAsync_DeviceOpensSuccessfully_ReturnsSuccess()
  {
    // Arrange
    _device.ResolveDeviceIndex("some-path").Returns(2);
    _device.Open(2).Returns(true);

    // Act
    OperationResultDto<bool> result = _sut.Open("some-path");

    Assert.Multiple(() =>
    {
      // Assert
      Assert.That(result.Success, Is.True);
      Assert.That(result.Data, Is.True);
    });
  }

  [Test]
  public void OpenAsync_ResolveDeviceIndexThrows_ReturnsErrorWithException()
  {
    // Arrange
    InvalidOperationException thrown = new InvalidOperationException("native failure");
    _device.ResolveDeviceIndex("some-path").Returns(_ => throw thrown);

    // Act
    OperationResultDto<bool> result = _sut.Open("some-path");

    Assert.Multiple(() =>
    {
      // Assert
      Assert.That(result.IsFailure, Is.True);
      Assert.That(result.Exception, Is.SameAs(thrown));
    });
  }

  [Test]
  public void OpenAsync_OpenThrows_ReturnsErrorWithException()
  {
    // Arrange
    InvalidOperationException thrown = new InvalidOperationException("native failure");
    _device.ResolveDeviceIndex("some-path").Returns(2);
    _device.Open(2).Returns(_ => throw thrown);

    // Act
    OperationResultDto<bool> result = _sut.Open("some-path");

    Assert.Multiple(() =>
    {
      // Assert
      Assert.That(result.IsFailure, Is.True);
      Assert.That(result.Exception, Is.SameAs(thrown));
    });
  }

  [Test]
  public void CaptureFrameAsync_ReadFrameReturnsNull_ReturnsError()
  {
    // Arrange
    _device.ReadFrame().Returns((byte[]?)null);

    // Act
    OperationResultDto<byte[]> result = _sut.CaptureFrame();

    // Assert
    Assert.That(result.IsFailure, Is.True);
  }

  [Test]
  public void CaptureFrameAsync_ReadFrameSucceeds_ReturnsSuccessWithFrameBytes()
  {
    // Arrange
    byte[] frameBytes = [1, 2, 3];
    _device.ReadFrame().Returns(frameBytes);

    // Act
    OperationResultDto<byte[]> result = _sut.CaptureFrame();

    Assert.Multiple(() =>
    {
      // Assert
      Assert.That(result.Success, Is.True);
      Assert.That(result.Data, Is.EqualTo(frameBytes));
    });
  }

  [Test]
  public void CaptureFrameAsync_ReadFrameThrows_ReturnsErrorWithException()
  {
    // Arrange
    InvalidOperationException thrown = new InvalidOperationException("native failure");
    _device.ReadFrame().Returns(_ => throw thrown);

    // Act
    OperationResultDto<byte[]> result = _sut.CaptureFrame();

    Assert.Multiple(() =>
    {
      // Assert
      Assert.That(result.IsFailure, Is.True);
      Assert.That(result.Exception, Is.SameAs(thrown));
    });
  }

  [Test]
  public void Dispose_Called_DisposesUnderlyingDevice()
  {
    // Act
    _sut.Dispose();

    // Assert
    _device.Received(1).Dispose();
  }
}
