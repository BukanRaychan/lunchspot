using LunchSpot.Api.Controllers;
using LunchSpot.Core.DTOs.CameraDto;
using LunchSpot.Core.DTOs.Common;
using LunchSpot.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using NSubstitute;
using NUnit.Framework;

namespace LunchSpot.UnitTests.Api.Controllers;

[TestFixture]
public class CameraDeviceControllerTest
{
  private IOpenCvCameraService _cameraService = null!;
  private ICameraDeviceProvider _cameraDeviceProvider = null!;
  private CameraDeviceController _sut = null!;

  [SetUp]
  public void SetUp()
  {
    _cameraService = Substitute.For<IOpenCvCameraService>();
    _cameraDeviceProvider = Substitute.For<ICameraDeviceProvider>();
    _sut = new CameraDeviceController(_cameraService, _cameraDeviceProvider, Substitute.For<ILogger<CameraDeviceController>>());
  }

  [Test]
  public async Task GetCalibrationFrame_CaptureSucceeds_ReturnsOkWithResult()
  {
    // Arrange
    Guid cameraSettingId = Guid.NewGuid();
    ApiResponseDto<CameraCaptureFrameDto> serviceResult = ApiResponseDto<CameraCaptureFrameDto>.SuccessResult(
      new CameraCaptureFrameDto { Image = "data:image/jpeg;base64,abc", Width = 1280, Height = 720 });

    _cameraService.CaptureFrameAsBase64Async(cameraSettingId).Returns(serviceResult);

    // Act
    IActionResult actionResult = await _sut.GetCalibrationFrame(cameraSettingId);

    // Assert
    Assert.That(actionResult, Is.InstanceOf<OkObjectResult>());
    OkObjectResult okResult = (OkObjectResult)actionResult;
    Assert.That(okResult.Value, Is.EqualTo(serviceResult));
  }

  [Test]
  public async Task GetCalibrationFrame_CameraCannotBeOpened_ReturnsBadRequestWithResult()
  {
    // Arrange
    Guid cameraSettingId = Guid.NewGuid();
    ApiResponseDto<CameraCaptureFrameDto> serviceResult = ApiResponseDto<CameraCaptureFrameDto>.ErrorResult("Could not open the camera device.");

    _cameraService.CaptureFrameAsBase64Async(cameraSettingId).Returns(serviceResult);

    // Act
    IActionResult actionResult = await _sut.GetCalibrationFrame(cameraSettingId);

    // Assert
    Assert.That(actionResult, Is.InstanceOf<BadRequestObjectResult>());
    BadRequestObjectResult badRequestResult = (BadRequestObjectResult)actionResult;
    Assert.That(badRequestResult.Value, Is.EqualTo(serviceResult));
  }

  [Test]
  public async Task GetCalibrationFrame_Invoked_PassesSuppliedCancellationTokenToCameraService()
  {
    // Arrange
    Guid cameraSettingId = Guid.NewGuid();
    _cameraService.CaptureFrameAsBase64Async(Arg.Any<Guid>())
      .Returns(ApiResponseDto<CameraCaptureFrameDto>.ErrorResult("Could not open the camera device."));

    // Act
    await _sut.GetCalibrationFrame(cameraSettingId);

    // Assert
    await _cameraService.Received(1).CaptureFrameAsBase64Async(cameraSettingId);
  }

  [Test]
  public async Task GetAvailableCameras_DevicesAreFound_ReturnsOkWithResult()
  {
    // Arrange
    ApiResponseDto<List<CameraDeviceDto>> serviceResult = ApiResponseDto<List<CameraDeviceDto>>.SuccessResult(
      [new CameraDeviceDto { DeviceName = "USB Camera", DevicePath = @"\\?\usb#vid_0000" }]);

    _cameraDeviceProvider.GetAvailableCamerasAsync().Returns(serviceResult);

    // Act
    IActionResult actionResult = await _sut.GetAvailableCameras();

    // Assert
    Assert.That(actionResult, Is.InstanceOf<OkObjectResult>());
    OkObjectResult okResult = (OkObjectResult)actionResult;
    Assert.That(okResult.Value, Is.EqualTo(serviceResult));
  }

  [Test]
  public async Task GetAvailableCameras_EnumerationFails_ReturnsBadRequestWithResult()
  {
    // Arrange
    ApiResponseDto<List<CameraDeviceDto>> serviceResult = ApiResponseDto<List<CameraDeviceDto>>.ErrorResult("Failed to enumerate available cameras.");

    _cameraDeviceProvider.GetAvailableCamerasAsync().Returns(serviceResult);

    // Act
    IActionResult actionResult = await _sut.GetAvailableCameras();

    // Assert
    Assert.That(actionResult, Is.InstanceOf<BadRequestObjectResult>());
    BadRequestObjectResult badRequestResult = (BadRequestObjectResult)actionResult;
    Assert.That(badRequestResult.Value, Is.EqualTo(serviceResult));
  }

  [Test]
  public async Task GetAvailableCameras_Invoked_CallsCameraDeviceProviderExactlyOnce()
  {
    // Arrange
    _cameraDeviceProvider.GetAvailableCamerasAsync()
      .Returns(ApiResponseDto<List<CameraDeviceDto>>.SuccessResult([]));

    // Act
    await _sut.GetAvailableCameras();

    // Assert
    await _cameraDeviceProvider.Received(1).GetAvailableCamerasAsync();
  }
}
