using LunchSpot.Api.Controllers;
using LunchSpot.Core.DTOs.Common;
using LunchSpot.Core.DTOs.OccupancySettingDto;
using LunchSpot.Core.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using NSubstitute;
using NUnit.Framework;

namespace LunchSpot.UnitTests.Api.Controllers;

[TestFixture]
public class OccupancySettingControllerTest
{
    private IOccupancySettingService _occupancySettingService = null!;
    private OccupancySettingController _sut = null!;

    [SetUp]
    public void SetUp()
    {
        _occupancySettingService = Substitute.For<IOccupancySettingService>();
        _sut = new OccupancySettingController(_occupancySettingService, Substitute.For<ILogger<OccupancySettingController>>());
    }

    [Test]
    public async Task GetSetting_ServiceReturnsSuccess_ReturnsOkWithResult()
    {
        // Arrange
        ApiResponseDto<OccupancySettingResponseDto> serviceResult = ApiResponseDto<OccupancySettingResponseDto>.SuccessResult(
            new OccupancySettingResponseDto { Id = 1, MinimumOverlapThreshold = 0.5 });

        _occupancySettingService.GetSettingAsync().Returns(serviceResult);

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
        ApiResponseDto<OccupancySettingResponseDto> serviceResult = ApiResponseDto<OccupancySettingResponseDto>.ErrorResult("Failed");

        _occupancySettingService.GetSettingAsync().Returns(serviceResult);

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
        UpdateOccupancySettingDto dto = new() { MinimumOverlapThreshold = 0.5 };
        ApiResponseDto<OccupancySettingResponseDto> serviceResult = ApiResponseDto<OccupancySettingResponseDto>.SuccessResult(
            new OccupancySettingResponseDto { Id = 1, MinimumOverlapThreshold = 0.5 });

        _occupancySettingService.UpdateSettingAsync(dto).Returns(serviceResult);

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
        UpdateOccupancySettingDto dto = new() { MinimumOverlapThreshold = 0.5 };
        ApiResponseDto<OccupancySettingResponseDto> serviceResult = ApiResponseDto<OccupancySettingResponseDto>.ErrorResult("Failed");

        _occupancySettingService.UpdateSettingAsync(dto).Returns(serviceResult);

        // Act
        IActionResult actionResult = await _sut.UpdateSetting(dto);

        // Assert
        Assert.That(actionResult, Is.InstanceOf<BadRequestObjectResult>());
        BadRequestObjectResult badRequestResult = (BadRequestObjectResult)actionResult;
        Assert.That(badRequestResult.Value, Is.EqualTo(serviceResult));
    }
}
