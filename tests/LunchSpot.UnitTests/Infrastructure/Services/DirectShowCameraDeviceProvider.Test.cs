using LunchSpot.Core.DTOs.CameraDto;
using LunchSpot.Core.DTOs.Common;
using LunchSpot.Core.Interfaces;
using LunchSpot.Core.Models;
using LunchSpot.Infrastructure.Services;
using NSubstitute;
using NUnit.Framework;

namespace LunchSpot.UnitTests.Infrastructure.Services;

[TestFixture]
public class DirectShowCameraDeviceProviderTest
{
  private ICameraDeviceEnumerator _enumerator = null!;
  private ICameraSettingRepository _cameraSettingRepository = null!;
  private DirectShowCameraDeviceProvider _sut = null!;

  [SetUp]
  public void SetUp()
  {
    _enumerator = Substitute.For<ICameraDeviceEnumerator>();
    _cameraSettingRepository = Substitute.For<ICameraSettingRepository>();
    _cameraSettingRepository.GetAllAsync().Returns([]);
    _sut = new DirectShowCameraDeviceProvider(_enumerator, _cameraSettingRepository);
  }

  [Test]
  public async Task GetAvailableCamerasAsync_NoCamerasFound_ReturnsSuccessWithEmptyList()
  {
    // Arrange
    _enumerator.Enumerate().Returns([]);

    // Act
    ApiResponseDto<List<CameraDeviceDto>> result = await _sut.GetAvailableCamerasAsync();

    Assert.Multiple(() =>
    {
      // Assert
      Assert.That(result.Success, Is.True);
      Assert.That(result.Data, Is.Empty);
    });
  }

  [Test]
  public async Task GetAvailableCamerasAsync_CamerasAreFound_ReturnsSuccessWithMappedCameras()
  {
    // Arrange
    List<CameraDeviceDto> cameras = [new() { DeviceName = "Webcam A", DevicePath = @"\\?\usb#vid_0001" }];
    _enumerator.Enumerate().Returns(cameras);

    // Act
    ApiResponseDto<List<CameraDeviceDto>> result = await _sut.GetAvailableCamerasAsync();

    Assert.Multiple(() =>
    {
      // Assert
      Assert.That(result.Success, Is.True);
      Assert.That(result.Data, Is.EqualTo(cameras));
    });
  }

  [Test]
  public async Task GetAvailableCamerasAsync_EnumeratorThrows_ReturnsErrorResult()
  {
    // Arrange
    InvalidOperationException thrown = new InvalidOperationException("native failure");
    _enumerator.Enumerate().Returns(_ => throw thrown);

    // Act
    ApiResponseDto<List<CameraDeviceDto>> result = await _sut.GetAvailableCamerasAsync();

    Assert.Multiple(() =>
    {
      // Assert
      Assert.That(result.Success, Is.False);
      Assert.That(result.Errors, Does.Contain(thrown.Message));
    });
  }

  [Test]
  public async Task GetAvailableCamerasAsync_CamerasAlreadyHaveACameraSetting_ExcludesThem()
  {
    // Arrange
    CameraDeviceDto usedCamera = new CameraDeviceDto { DeviceName = "Used Camera", DevicePath = @"\\?\usb#vid_0002" };
    CameraDeviceDto unusedCamera = new CameraDeviceDto { DeviceName = "Unused Camera", DevicePath = @"\\?\usb#vid_0003" };
    _enumerator.Enumerate().Returns([usedCamera, unusedCamera]);
    _cameraSettingRepository.GetAllAsync().Returns(
      [new CameraSetting { DevicePath = usedCamera.DevicePath, CanteenId = null }]);

    // Act
    ApiResponseDto<List<CameraDeviceDto>> result = await _sut.GetAvailableCamerasAsync();

    // Assert
    Assert.That(result.Data, Has.Count.EqualTo(1));
    Assert.That(result.Data![0].DevicePath, Is.EqualTo(unusedCamera.DevicePath));
  }

  [Test]
  public async Task GetAvailableCamerasAsync_CameraSettingNotYetAssignedToACanteen_StillExcludesTheCamera()
  {
    // Arrange
    CameraDeviceDto camera = new CameraDeviceDto { DeviceName = "Unassigned Camera", DevicePath = @"\\?\usb#vid_0004" };
    _enumerator.Enumerate().Returns([camera]);
    _cameraSettingRepository.GetAllAsync().Returns(
      [new CameraSetting { DevicePath = camera.DevicePath, CanteenId = null }]);

    // Act
    ApiResponseDto<List<CameraDeviceDto>> result = await _sut.GetAvailableCamerasAsync();

    // Assert
    Assert.That(result.Data, Is.Empty);
  }
}
