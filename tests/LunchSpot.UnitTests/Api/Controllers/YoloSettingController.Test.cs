using LunchSpot.Api.Controllers;
using LunchSpot.Core.DTOs.Common;
using LunchSpot.Core.DTOs.YoloSettingDto;
using LunchSpot.Core.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using NSubstitute;
using NUnit.Framework;

namespace LunchSpot.UnitTests.Api.Controllers;

[TestFixture]
public class YoloSettingControllerTest
{
  private IYoloSettingService _yoloSettingService = null!;
  private YoloSettingController _sut = null!;

  [SetUp]
  public void SetUp()
  {
    _yoloSettingService = Substitute.For<IYoloSettingService>();
    _sut = new YoloSettingController(_yoloSettingService, Substitute.For<ILogger<YoloSettingController>>());
  }

  [Test]
  public async Task GetSetting_ServiceReturnsSuccess_ReturnsOkWithResult()
  {
    // Arrange
    ApiResponseDto<YoloSettingResponseDto> serviceResult = ApiResponseDto<YoloSettingResponseDto>.SuccessResult(
      new YoloSettingResponseDto { Id = 1, ConfidenceThreshold = 0.25, IouThreshold = 0.7 });

    _yoloSettingService.GetSettingAsync().Returns(serviceResult);

    // Act
    IActionResult actionResult = await _sut.GetSetting();

    // Assert
    Assert.That(actionResult, Is.InstanceOf<OkObjectResult>());
    OkObjectResult okResult = (OkObjectResult)actionResult;
    Assert.That(okResult.Value, Is.EqualTo(serviceResult));
  }

  [Test]
  public async Task GetSetting_ServiceReportsFailure_ReturnsBadRequestWithResult()
  {
    // Arrange
    ApiResponseDto<YoloSettingResponseDto> serviceResult = ApiResponseDto<YoloSettingResponseDto>.ErrorResult("Failed to retrieve setting.");

    _yoloSettingService.GetSettingAsync().Returns(serviceResult);

    // Act
    IActionResult actionResult = await _sut.GetSetting();

    // Assert
    Assert.That(actionResult, Is.InstanceOf<BadRequestObjectResult>());
    BadRequestObjectResult badRequestResult = (BadRequestObjectResult)actionResult;
    Assert.That(badRequestResult.Value, Is.EqualTo(serviceResult));
  }

  [Test]
  public async Task UpdateSetting_UpdateSucceeds_ReturnsOkWithResult()
  {
    // Arrange
    UpdateYoloSettingDto dto = new() { ConfidenceThreshold = 0.6, IouThreshold = 0.8 };
    ApiResponseDto<YoloSettingResponseDto> serviceResult = ApiResponseDto<YoloSettingResponseDto>.SuccessResult(
      new YoloSettingResponseDto { Id = 1, ConfidenceThreshold = 0.6, IouThreshold = 0.8 });

    _yoloSettingService.UpdateSettingAsync(dto).Returns(serviceResult);

    // Act
    IActionResult actionResult = await _sut.UpdateSetting(dto);

    // Assert
    Assert.That(actionResult, Is.InstanceOf<OkObjectResult>());
    OkObjectResult okResult = (OkObjectResult)actionResult;
    Assert.That(okResult.Value, Is.EqualTo(serviceResult));
  }

  [Test]
  public async Task UpdateSetting_ServiceReportsFailure_ReturnsBadRequestWithResult()
  {
    // Arrange
    UpdateYoloSettingDto dto = new() { ConfidenceThreshold = 0.6, IouThreshold = 0.8 };
    ApiResponseDto<YoloSettingResponseDto> serviceResult = ApiResponseDto<YoloSettingResponseDto>.ErrorResult("Update failed.");

    _yoloSettingService.UpdateSettingAsync(dto).Returns(serviceResult);

    // Act
    IActionResult actionResult = await _sut.UpdateSetting(dto);

    // Assert
    Assert.That(actionResult, Is.InstanceOf<BadRequestObjectResult>());
    BadRequestObjectResult badRequestResult = (BadRequestObjectResult)actionResult;
    Assert.That(badRequestResult.Value, Is.EqualTo(serviceResult));
  }
}
