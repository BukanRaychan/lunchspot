using LunchSpot.Api.Controllers;
using LunchSpot.Core.DTOs.Common;
using LunchSpot.Core.DTOs.StatusDto;
using LunchSpot.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using NSubstitute;
using NUnit.Framework;

namespace LunchSpot.UnitTests.Api.Controllers;

[TestFixture]
public class StatusControllerTest
{
  private IStatusService _statusService = null!;
  private ILogger<StatusController> _logger = null!;
  private StatusController _sut = null!;

  [SetUp]
  public void SetUp()
  {
    _statusService = Substitute.For<IStatusService>();
    _logger = Substitute.For<ILogger<StatusController>>();
    _sut = new StatusController(_statusService, _logger);
  }

  [Test]
  public async Task GetAll_ServiceReturnsSuccess_ReturnsOkObjectResult()
  {
    // Arrange
    List<StatusResponseDto> responseDtos = [new() { Id = 1, Name = "Available" }];
    ApiResponseDto<List<StatusResponseDto>> apiResponse = ApiResponseDto<List<StatusResponseDto>>.SuccessResult(responseDtos);
    _statusService.GetAllStatusesAsync().Returns(apiResponse);

    // Act
    IActionResult actionResult = await _sut.GetAll();

    // Assert
    Assert.That(actionResult, Is.InstanceOf<OkObjectResult>());
    OkObjectResult okResult = (OkObjectResult)actionResult;
    Assert.That(okResult.Value, Is.EqualTo(apiResponse));
  }

  [Test]
  public async Task GetAll_ServiceReturnsFailure_ReturnsBadRequest()
  {
    // Arrange
    ApiResponseDto<List<StatusResponseDto>> apiResponse = ApiResponseDto<List<StatusResponseDto>>.ErrorResult("Failed to get statuses.");
    _statusService.GetAllStatusesAsync().Returns(apiResponse);

    // Act
    IActionResult actionResult = await _sut.GetAll();

    // Assert
    Assert.That(actionResult, Is.InstanceOf<BadRequestObjectResult>());
    BadRequestObjectResult badRequestResult = (BadRequestObjectResult)actionResult;
    Assert.That(badRequestResult.Value, Is.EqualTo(apiResponse));
  }

  [Test]
  public async Task GetById_ServiceReturnsSuccess_ReturnsOkObjectResult()
  {
    // Arrange
    const int id = 1;
    ApiResponseDto<StatusResponseDto> apiResponse = ApiResponseDto<StatusResponseDto>.SuccessResult(new StatusResponseDto { Id = id, Name = "Available" });
    _statusService.GetStatusByIdAsync(id).Returns(apiResponse);

    // Act
    IActionResult actionResult = await _sut.GetById(id);

    // Assert
    Assert.That(actionResult, Is.InstanceOf<OkObjectResult>());
    OkObjectResult okResult = (OkObjectResult)actionResult;
    Assert.That(okResult.Value, Is.EqualTo(apiResponse));
  }

  [Test]
  public async Task GetById_ServiceReturnsFailure_ReturnsBadRequest()
  {
    // Arrange
    const int id = 1;
    ApiResponseDto<StatusResponseDto> apiResponse = ApiResponseDto<StatusResponseDto>.ErrorResult("Status not found.");
    _statusService.GetStatusByIdAsync(id).Returns(apiResponse);

    // Act
    IActionResult actionResult = await _sut.GetById(id);

    // Assert
    Assert.That(actionResult, Is.InstanceOf<BadRequestObjectResult>());
    BadRequestObjectResult badRequestResult = (BadRequestObjectResult)actionResult;
    Assert.That(badRequestResult.Value, Is.EqualTo(apiResponse));
  }
}
