using LunchSpot.Api.Controllers;
using LunchSpot.Core.DTOs.CanteenDto;
using LunchSpot.Core.DTOs.Common;
using LunchSpot.Core.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using NSubstitute;
using NUnit.Framework;

namespace LunchSpot.UnitTests.Api.Controllers;

[TestFixture]
public class CanteenControllerTest
{
  private ICanteenService _canteenService = null!;
  private ILogger<CanteenController> _logger = null!;
  private CanteenController _sut = null!;

  [SetUp]
  public void SetUp()
  {
    _canteenService = Substitute.For<ICanteenService>();
    _logger = Substitute.For<ILogger<CanteenController>>();
    _sut = new CanteenController(_canteenService, _logger);
  }

  [Test]
  public async Task Create_CreationSucceeds_ReturnsOkWithResult()
  {
    // Arrange
    CreateCanteenDto dto = new() { Name = "New Canteen" };
    ApiResponseDto<CanteenResponseDto> serviceResult = ApiResponseDto<CanteenResponseDto>.SuccessResult(
      new CanteenResponseDto { Id = Guid.NewGuid(), Name = dto.Name });

    _canteenService.CreateCanteenAsync(dto).Returns(serviceResult);

    // Act
    IActionResult actionResult = await _sut.Create(dto);

    // Assert
    Assert.That(actionResult, Is.InstanceOf<OkObjectResult>());
    OkObjectResult okResult = (OkObjectResult)actionResult;
    Assert.That(okResult.Value, Is.EqualTo(serviceResult));
  }

  [Test]
  public async Task Create_CreationFails_ReturnsBadRequestWithResult()
  {
    // Arrange
    CreateCanteenDto dto = new() { Name = string.Empty };
    ApiResponseDto<CanteenResponseDto> serviceResult = ApiResponseDto<CanteenResponseDto>.ErrorResult("Name is required.");

    _canteenService.CreateCanteenAsync(dto).Returns(serviceResult);

    // Act
    IActionResult actionResult = await _sut.Create(dto);

    // Assert
    Assert.That(actionResult, Is.InstanceOf<BadRequestObjectResult>());
    BadRequestObjectResult badRequestResult = (BadRequestObjectResult)actionResult;
    Assert.That(badRequestResult.Value, Is.EqualTo(serviceResult));
  }

  [Test]
  public async Task Create_Invoked_CallsCanteenServiceWithSuppliedDto()
  {
    // Arrange
    CreateCanteenDto dto = new() { Name = "Canteen X" };
    _canteenService.CreateCanteenAsync(Arg.Any<CreateCanteenDto>())
      .Returns(ApiResponseDto<CanteenResponseDto>.SuccessResult(new CanteenResponseDto()));

    // Act
    await _sut.Create(dto);

    // Assert
    await _canteenService.Received(1).CreateCanteenAsync(dto);
  }

  [Test]
  public async Task GetAll_CanteensExist_ReturnsOkWithResult()
  {
    // Arrange
    PaginationQueryDto pagination = new() { PageNumber = 1, PageSize = 10 };
    var pagedData = PagedResponseDto<CanteenResponseDto>.Create(
      new List<CanteenResponseDto> { new() { Id = Guid.NewGuid(), Name = "Main Canteen" } },
      pageNumber: 1, pageSize: 10, totalRecords: 1);
    ApiResponseDto<PagedResponseDto<CanteenResponseDto>> serviceResult =
      ApiResponseDto<PagedResponseDto<CanteenResponseDto>>.SuccessResult(pagedData);

    _canteenService.GetPagedAsync(pagination).Returns(serviceResult);

    // Act
    IActionResult actionResult = await _sut.GetAll(pagination);

    // Assert
    Assert.That(actionResult, Is.InstanceOf<OkObjectResult>());
    OkObjectResult okResult = (OkObjectResult)actionResult;
    Assert.That(okResult.Value, Is.EqualTo(serviceResult));
  }

  [Test]
  public async Task GetAll_NoCanteensExist_ReturnsOkWithEmptyList()
  {
    // Arrange
    PaginationQueryDto pagination = new() { PageNumber = 1, PageSize = 10 };
    var pagedData = PagedResponseDto<CanteenResponseDto>.Create(new List<CanteenResponseDto>(), pageNumber: 1, pageSize: 10, totalRecords: 0);
    ApiResponseDto<PagedResponseDto<CanteenResponseDto>> serviceResult =
      ApiResponseDto<PagedResponseDto<CanteenResponseDto>>.SuccessResult(pagedData);

    _canteenService.GetPagedAsync(pagination).Returns(serviceResult);

    // Act
    IActionResult actionResult = await _sut.GetAll(pagination);

    // Assert
    Assert.That(actionResult, Is.InstanceOf<OkObjectResult>());
    OkObjectResult okResult = (OkObjectResult)actionResult;
    Assert.That(okResult.Value, Is.InstanceOf<ApiResponseDto<PagedResponseDto<CanteenResponseDto>>>());
    var value = (ApiResponseDto<PagedResponseDto<CanteenResponseDto>>)okResult.Value!;
    Assert.That(value.Data!.Data, Is.Empty);
  }

  [Test]
  public async Task GetAll_Invoked_CallsCanteenServiceExactlyOnce()
  {
    // Arrange
    PaginationQueryDto pagination = new() { PageNumber = 1, PageSize = 10 };
    var pagedData = PagedResponseDto<CanteenResponseDto>.Create(new List<CanteenResponseDto>(), pageNumber: 1, pageSize: 10, totalRecords: 0);
    _canteenService.GetPagedAsync(pagination).Returns(ApiResponseDto<PagedResponseDto<CanteenResponseDto>>.SuccessResult(pagedData));

    // Act
    await _sut.GetAll(pagination);

    // Assert
    await _canteenService.Received(1).GetPagedAsync(pagination);
  }

  [Test]
  public async Task GetAll_GetFails_ReturnsBadRequestWithResult()
  {
    // Arrange
    PaginationQueryDto pagination = new() { PageNumber = 1, PageSize = 10 };
    ApiResponseDto<PagedResponseDto<CanteenResponseDto>> serviceResult =
      ApiResponseDto<PagedResponseDto<CanteenResponseDto>>.ErrorResult("Failed to get canteens.");

    _canteenService.GetPagedAsync(pagination).Returns(serviceResult);

    // Act
    IActionResult actionResult = await _sut.GetAll(pagination);

    // Assert
    Assert.That(actionResult, Is.InstanceOf<BadRequestObjectResult>());
    BadRequestObjectResult badRequestResult = (BadRequestObjectResult)actionResult;
    Assert.That(badRequestResult.Value, Is.EqualTo(serviceResult));
  }

  [Test]
  public async Task GetById_CanteenExists_ReturnsOkWithResult()
  {
    // Arrange
    Guid id = Guid.NewGuid();
    ApiResponseDto<CanteenDetailsResponseDto> serviceResult = ApiResponseDto<CanteenDetailsResponseDto>.SuccessResult(
      new CanteenDetailsResponseDto { Id = id, Name = "Main Canteen" });

    _canteenService.GetCanteenByIdAsync(id).Returns(serviceResult);

    // Act
    IActionResult actionResult = await _sut.GetById(id);

    // Assert
    Assert.That(actionResult, Is.InstanceOf<OkObjectResult>());
    OkObjectResult okResult = (OkObjectResult)actionResult;
    Assert.That(okResult.Value, Is.EqualTo(serviceResult));
  }

  [Test]
  public async Task GetById_CanteenDoesNotExist_ReturnsBadRequestWithResult()
  {
    // Arrange
    Guid id = Guid.NewGuid();
    ApiResponseDto<CanteenDetailsResponseDto> serviceResult = ApiResponseDto<CanteenDetailsResponseDto>.ErrorResult("Canteen not found.");

    _canteenService.GetCanteenByIdAsync(id).Returns(serviceResult);

    // Act
    IActionResult actionResult = await _sut.GetById(id);

    // Assert
    Assert.That(actionResult, Is.InstanceOf<BadRequestObjectResult>());
    BadRequestObjectResult badRequestResult = (BadRequestObjectResult)actionResult;
    Assert.That(badRequestResult.Value, Is.EqualTo(serviceResult));
  }

  [Test]
  public async Task GetById_Invoked_CallsCanteenServiceWithSuppliedId()
  {
    // Arrange
    Guid id = Guid.NewGuid();
    _canteenService.GetCanteenByIdAsync(Arg.Any<Guid>())
      .Returns(ApiResponseDto<CanteenDetailsResponseDto>.ErrorResult("Canteen not found."));

    // Act
    await _sut.GetById(id);

    // Assert
    await _canteenService.Received(1).GetCanteenByIdAsync(id);
  }

  [Test]
  public async Task Update_UpdateSucceeds_ReturnsOkWithResult()
  {
    // Arrange
    Guid id = Guid.NewGuid();
    UpdateCanteenDto dto = new() { Name = "Renamed Canteen" };
    ApiResponseDto<CanteenResponseDto> serviceResult = ApiResponseDto<CanteenResponseDto>.SuccessResult(
      new CanteenResponseDto { Id = id, Name = dto.Name });

    _canteenService.UpdateCanteenAsync(id, dto).Returns(serviceResult);

    // Act
    IActionResult actionResult = await _sut.Update(id, dto);

    // Assert
    Assert.That(actionResult, Is.InstanceOf<OkObjectResult>());
    OkObjectResult okResult = (OkObjectResult)actionResult;
    Assert.That(okResult.Value, Is.EqualTo(serviceResult));
  }

  [Test]
  public async Task Update_CanteenDoesNotExist_ReturnsBadRequestWithResult()
  {
    // Arrange
    Guid id = Guid.NewGuid();
    UpdateCanteenDto dto = new() { Name = "Renamed Canteen" };
    ApiResponseDto<CanteenResponseDto> serviceResult = ApiResponseDto<CanteenResponseDto>.ErrorResult("Canteen not found.");

    _canteenService.UpdateCanteenAsync(id, dto).Returns(serviceResult);

    // Act
    IActionResult actionResult = await _sut.Update(id, dto);

    // Assert
    Assert.That(actionResult, Is.InstanceOf<BadRequestObjectResult>());
    BadRequestObjectResult badRequestResult = (BadRequestObjectResult)actionResult;
    Assert.That(badRequestResult.Value, Is.EqualTo(serviceResult));
  }

  [Test]
  public async Task Update_Invoked_CallsCanteenServiceWithSuppliedIdAndDto()
  {
    // Arrange
    Guid id = Guid.NewGuid();
    UpdateCanteenDto dto = new() { Name = "Canteen Y" };
    _canteenService.UpdateCanteenAsync(Arg.Any<Guid>(), Arg.Any<UpdateCanteenDto>())
      .Returns(ApiResponseDto<CanteenResponseDto>.ErrorResult("Canteen not found."));

    // Act
    await _sut.Update(id, dto);

    // Assert
    await _canteenService.Received(1).UpdateCanteenAsync(id, dto);
  }

  [Test]
  public async Task Delete_DeleteSucceeds_ReturnsOkWithResult()
  {
    // Arrange
    Guid id = Guid.NewGuid();
    ApiResponseDto<bool> serviceResult = ApiResponseDto<bool>.SuccessResult(true);

    _canteenService.DeleteCanteenAsync(id).Returns(serviceResult);

    // Act
    IActionResult actionResult = await _sut.Delete(id);

    // Assert
    Assert.That(actionResult, Is.InstanceOf<OkObjectResult>());
    OkObjectResult okResult = (OkObjectResult)actionResult;
    Assert.That(okResult.Value, Is.EqualTo(serviceResult));
  }

  [Test]
  public async Task Delete_CanteenDoesNotExist_ReturnsBadRequestWithResult()
  {
    // Arrange
    Guid id = Guid.NewGuid();
    ApiResponseDto<bool> serviceResult = ApiResponseDto<bool>.ErrorResult("Canteen not found.");

    _canteenService.DeleteCanteenAsync(id).Returns(serviceResult);

    // Act
    IActionResult actionResult = await _sut.Delete(id);

    // Assert
    Assert.That(actionResult, Is.InstanceOf<BadRequestObjectResult>());
    BadRequestObjectResult badRequestResult = (BadRequestObjectResult)actionResult;
    Assert.That(badRequestResult.Value, Is.EqualTo(serviceResult));
  }

  [Test]
  public async Task Delete_Invoked_CallsCanteenServiceWithSuppliedId()
  {
    // Arrange
    Guid id = Guid.NewGuid();
    _canteenService.DeleteCanteenAsync(Arg.Any<Guid>())
      .Returns(ApiResponseDto<bool>.ErrorResult("Canteen not found."));

    // Act
    await _sut.Delete(id);

    // Assert
    await _canteenService.Received(1).DeleteCanteenAsync(id);
  }
}
