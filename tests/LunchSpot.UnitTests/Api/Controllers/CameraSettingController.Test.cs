using LunchSpot.Api.Controllers;
using LunchSpot.Core.DTOs.CameraDto;
using LunchSpot.Core.DTOs.Common;
using LunchSpot.Core.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using NSubstitute;
using NUnit.Framework;

namespace LunchSpot.UnitTests.Api.Controllers;

[TestFixture]
public class CameraSettingControllerTest
{
  private ICameraSettingService _cameraSettingService = null!;
  private CameraSettingController _sut = null!;

  [SetUp]
  public void SetUp()
  {
    _cameraSettingService = Substitute.For<ICameraSettingService>();
    _sut = new CameraSettingController(_cameraSettingService, Substitute.For<ILogger<CameraSettingController>>());
  }

  [Test]
  public async Task Create_CreationSucceeds_ReturnsOkWithResult()
  {
    // Arrange
    CreateCameraSettingDto dto = new() { DeviceName = "USB Camera", DevicePath = @"\\?\usb#1", DelayedIntervalSeconds = 5 };
    ApiResponseDto<CameraSettingResponseDto> serviceResult = ApiResponseDto<CameraSettingResponseDto>.SuccessResult(
      new CameraSettingResponseDto { Id = Guid.NewGuid(), DeviceName = dto.DeviceName });

    _cameraSettingService.CreateCameraSettingAsync(dto).Returns(serviceResult);

    // Act
    IActionResult actionResult = await _sut.Create(dto);

    // Assert
    Assert.That(actionResult, Is.InstanceOf<OkObjectResult>());
    OkObjectResult okResult = (OkObjectResult)actionResult;
    Assert.That(okResult.Value, Is.EqualTo(serviceResult));
  }

  [Test]
  public async Task Create_ServiceReportsFailure_ReturnsBadRequestWithResult()
  {
    // Arrange
    CreateCameraSettingDto dto = new() { CanteenId = Guid.NewGuid(), DeviceName = "USB Camera", DevicePath = @"\\?\usb#1" };
    ApiResponseDto<CameraSettingResponseDto> serviceResult = ApiResponseDto<CameraSettingResponseDto>.ErrorResult("Canteen not found.");

    _cameraSettingService.CreateCameraSettingAsync(dto).Returns(serviceResult);

    // Act
    IActionResult actionResult = await _sut.Create(dto);

    // Assert
    Assert.That(actionResult, Is.InstanceOf<BadRequestObjectResult>());
    BadRequestObjectResult badRequestResult = (BadRequestObjectResult)actionResult;
    Assert.That(badRequestResult.Value, Is.EqualTo(serviceResult));
  }

  [Test]
  public async Task Update_UpdateSucceeds_ReturnsOkWithResult()
  {
    // Arrange
    Guid id = Guid.NewGuid();
    UpdateCameraSettingDto dto = new() { DeviceName = "Updated Camera", DevicePath = @"\\?\usb#2", DelayedIntervalSeconds = 10, IsActive = true };
    ApiResponseDto<CameraSettingResponseDto> serviceResult = ApiResponseDto<CameraSettingResponseDto>.SuccessResult(
      new CameraSettingResponseDto { Id = id, DeviceName = dto.DeviceName });

    _cameraSettingService.UpdateCameraSettingAsync(id, dto).Returns(serviceResult);

    // Act
    IActionResult actionResult = await _sut.Update(id, dto);

    // Assert
    Assert.That(actionResult, Is.InstanceOf<OkObjectResult>());
    OkObjectResult okResult = (OkObjectResult)actionResult;
    Assert.That(okResult.Value, Is.EqualTo(serviceResult));
  }

  [Test]
  public async Task Update_CameraSettingNotFound_ReturnsBadRequestWithResult()
  {
    // Arrange
    Guid id = Guid.NewGuid();
    UpdateCameraSettingDto dto = new() { DeviceName = "Camera" };
    ApiResponseDto<CameraSettingResponseDto> serviceResult = ApiResponseDto<CameraSettingResponseDto>.ErrorResult("Camera setting not found.");

    _cameraSettingService.UpdateCameraSettingAsync(id, dto).Returns(serviceResult);

    // Act
    IActionResult actionResult = await _sut.Update(id, dto);

    // Assert
    Assert.That(actionResult, Is.InstanceOf<BadRequestObjectResult>());
    BadRequestObjectResult badRequestResult = (BadRequestObjectResult)actionResult;
    Assert.That(badRequestResult.Value, Is.EqualTo(serviceResult));
  }

  [Test]
  public async Task GetById_SettingExists_ReturnsOkWithResult()
  {
    // Arrange
    Guid id = Guid.NewGuid();
    ApiResponseDto<CameraSettingResponseDto> serviceResult = ApiResponseDto<CameraSettingResponseDto>.SuccessResult(
      new CameraSettingResponseDto { Id = id, DeviceName = "Camera" });

    _cameraSettingService.GetCameraSettingByIdAsync(id).Returns(serviceResult);

    // Act
    IActionResult actionResult = await _sut.GetById(id);

    // Assert
    Assert.That(actionResult, Is.InstanceOf<OkObjectResult>());
    OkObjectResult okResult = (OkObjectResult)actionResult;
    Assert.That(okResult.Value, Is.EqualTo(serviceResult));
  }

  [Test]
  public async Task GetById_SettingNotFound_ReturnsBadRequestWithResult()
  {
    // Arrange
    Guid id = Guid.NewGuid();
    ApiResponseDto<CameraSettingResponseDto> serviceResult = ApiResponseDto<CameraSettingResponseDto>.ErrorResult("Camera setting not found.");

    _cameraSettingService.GetCameraSettingByIdAsync(id).Returns(serviceResult);

    // Act
    IActionResult actionResult = await _sut.GetById(id);

    // Assert
    Assert.That(actionResult, Is.InstanceOf<BadRequestObjectResult>());
    BadRequestObjectResult badRequestResult = (BadRequestObjectResult)actionResult;
    Assert.That(badRequestResult.Value, Is.EqualTo(serviceResult));
  }

  [Test]
  public async Task GetByCanteenId_SettingExists_ReturnsOkWithResult()
  {
    // Arrange
    Guid canteenId = Guid.NewGuid();
    ApiResponseDto<CameraSettingResponseDto> serviceResult = ApiResponseDto<CameraSettingResponseDto>.SuccessResult(
      new CameraSettingResponseDto { Id = Guid.NewGuid(), DeviceName = "Camera" });

    _cameraSettingService.GetCameraSettingByCanteenIdAsync(canteenId).Returns(serviceResult);

    // Act
    IActionResult actionResult = await _sut.GetByCanteenId(canteenId);

    // Assert
    Assert.That(actionResult, Is.InstanceOf<OkObjectResult>());
    OkObjectResult okResult = (OkObjectResult)actionResult;
    Assert.That(okResult.Value, Is.EqualTo(serviceResult));
  }

  [Test]
  public async Task GetByCanteenId_SettingNotFound_ReturnsBadRequestWithResult()
  {
    // Arrange
    Guid canteenId = Guid.NewGuid();
    ApiResponseDto<CameraSettingResponseDto> serviceResult = ApiResponseDto<CameraSettingResponseDto>.ErrorResult("Camera setting not found.");

    _cameraSettingService.GetCameraSettingByCanteenIdAsync(canteenId).Returns(serviceResult);

    // Act
    IActionResult actionResult = await _sut.GetByCanteenId(canteenId);

    // Assert
    Assert.That(actionResult, Is.InstanceOf<BadRequestObjectResult>());
    BadRequestObjectResult badRequestResult = (BadRequestObjectResult)actionResult;
    Assert.That(badRequestResult.Value, Is.EqualTo(serviceResult));
  }

  [Test]
  public async Task Delete_DeleteSucceeds_ReturnsOkWithResult()
  {
    // Arrange
    Guid id = Guid.NewGuid();
    ApiResponseDto<bool> serviceResult = ApiResponseDto<bool>.SuccessResult(true);

    _cameraSettingService.DeleteCameraSettingAsync(id).Returns(serviceResult);

    // Act
    IActionResult actionResult = await _sut.Delete(id);

    // Assert
    Assert.That(actionResult, Is.InstanceOf<OkObjectResult>());
    OkObjectResult okResult = (OkObjectResult)actionResult;
    Assert.That(okResult.Value, Is.EqualTo(serviceResult));
  }

  [Test]
  public async Task Delete_SettingNotFound_ReturnsBadRequestWithResult()
  {
    // Arrange
    Guid id = Guid.NewGuid();
    ApiResponseDto<bool> serviceResult = ApiResponseDto<bool>.ErrorResult("Camera setting not found.");

    _cameraSettingService.DeleteCameraSettingAsync(id).Returns(serviceResult);

    // Act
    IActionResult actionResult = await _sut.Delete(id);

    // Assert
    Assert.That(actionResult, Is.InstanceOf<BadRequestObjectResult>());
    BadRequestObjectResult badRequestResult = (BadRequestObjectResult)actionResult;
    Assert.That(badRequestResult.Value, Is.EqualTo(serviceResult));
  }
}
