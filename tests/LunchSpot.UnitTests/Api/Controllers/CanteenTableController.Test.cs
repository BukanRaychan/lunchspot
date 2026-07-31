using LunchSpot.Api.Controllers;
using LunchSpot.Core.DTOs.CanteenTableDto;
using LunchSpot.Core.DTOs.Common;
using LunchSpot.Core.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using NSubstitute;
using NUnit.Framework;

namespace LunchSpot.UnitTests.Api.Controllers;

[TestFixture]
public class CanteenTableControllerTest
{
  private ICanteenTableService _canteenTableService = null!;
  private ILogger<CanteenTableController> _logger = null!;
  private CanteenTableController _sut = null!;

  [SetUp]
  public void SetUp()
  {
    _canteenTableService = Substitute.For<ICanteenTableService>();
    _logger = Substitute.For<ILogger<CanteenTableController>>();
    _sut = new CanteenTableController(_canteenTableService, _logger);
  }

  [Test]
  public async Task GetAll_TablesExist_ReturnsOkWithResult()
  {
    // Arrange
    PaginationQueryDto pagination = new() { PageNumber = 1, PageSize = 10 };
    var pagedData = PagedResponseDto<CanteenTableResponseDto>.Create(
      new List<CanteenTableResponseDto> { new() { Id = Guid.NewGuid(), Name = "Table 1" } },
      pageNumber: 1, pageSize: 10, totalRecords: 1);
    ApiResponseDto<PagedResponseDto<CanteenTableResponseDto>> serviceResult =
      ApiResponseDto<PagedResponseDto<CanteenTableResponseDto>>.SuccessResult(pagedData);

    _canteenTableService.GetPagedAsync(pagination).Returns(serviceResult);

    // Act
    IActionResult actionResult = await _sut.GetAll(pagination);

    // Assert
    Assert.That(actionResult, Is.InstanceOf<OkObjectResult>());
    OkObjectResult okResult = (OkObjectResult)actionResult;
    Assert.That(okResult.Value, Is.EqualTo(serviceResult));
  }

  [Test]
  public async Task GetAll_NoTablesExist_ReturnsOkWithEmptyList()
  {
    // Arrange
    PaginationQueryDto pagination = new() { PageNumber = 1, PageSize = 10 };
    var pagedData = PagedResponseDto<CanteenTableResponseDto>.Create(new List<CanteenTableResponseDto>(), pageNumber: 1, pageSize: 10, totalRecords: 0);
    ApiResponseDto<PagedResponseDto<CanteenTableResponseDto>> serviceResult =
      ApiResponseDto<PagedResponseDto<CanteenTableResponseDto>>.SuccessResult(pagedData);

    _canteenTableService.GetPagedAsync(pagination).Returns(serviceResult);

    // Act
    IActionResult actionResult = await _sut.GetAll(pagination);

    // Assert
    Assert.That(actionResult, Is.InstanceOf<OkObjectResult>());
    OkObjectResult okResult = (OkObjectResult)actionResult;
    Assert.That(okResult.Value, Is.InstanceOf<ApiResponseDto<PagedResponseDto<CanteenTableResponseDto>>>());
    var value = (ApiResponseDto<PagedResponseDto<CanteenTableResponseDto>>)okResult.Value!;
    Assert.That(value.Data!.Data, Is.Empty);
  }

  [Test]
  public async Task GetAll_GetFails_ReturnsBadRequestWithResult()
  {
    // Arrange
    PaginationQueryDto pagination = new() { PageNumber = 1, PageSize = 10 };
    ApiResponseDto<PagedResponseDto<CanteenTableResponseDto>> serviceResult =
      ApiResponseDto<PagedResponseDto<CanteenTableResponseDto>>.ErrorResult("Failed to get tables.");

    _canteenTableService.GetPagedAsync(pagination).Returns(serviceResult);

    // Act
    IActionResult actionResult = await _sut.GetAll(pagination);

    // Assert
    Assert.That(actionResult, Is.InstanceOf<BadRequestObjectResult>());
    BadRequestObjectResult badRequestResult = (BadRequestObjectResult)actionResult;
    Assert.That(badRequestResult.Value, Is.EqualTo(serviceResult));
  }

  [Test]
  public async Task GetAll_Invoked_CallsCanteenTableServiceExactlyOnce()
  {
    // Arrange
    PaginationQueryDto pagination = new() { PageNumber = 1, PageSize = 10 };
    var pagedData = PagedResponseDto<CanteenTableResponseDto>.Create(new List<CanteenTableResponseDto>(), pageNumber: 1, pageSize: 10, totalRecords: 0);
    _canteenTableService.GetPagedAsync(pagination).Returns(ApiResponseDto<PagedResponseDto<CanteenTableResponseDto>>.SuccessResult(pagedData));

    // Act
    await _sut.GetAll(pagination);

    // Assert
    await _canteenTableService.Received(1).GetPagedAsync(pagination);
  }

  [Test]
  public async Task GetById_TableExists_ReturnsOkWithResult()
  {
    // Arrange
    Guid id = Guid.NewGuid();
    ApiResponseDto<CanteenTableResponseDto> serviceResult = ApiResponseDto<CanteenTableResponseDto>.SuccessResult(
      new CanteenTableResponseDto { Id = id, Name = "Table 1" });

    _canteenTableService.GetByIdAsync(id).Returns(serviceResult);

    // Act
    IActionResult actionResult = await _sut.GetById(id);

    // Assert
    Assert.That(actionResult, Is.InstanceOf<OkObjectResult>());
    OkObjectResult okResult = (OkObjectResult)actionResult;
    Assert.That(okResult.Value, Is.EqualTo(serviceResult));
  }

  [Test]
  public async Task GetById_TableDoesNotExist_ReturnsBadRequestWithResult()
  {
    // Arrange
    Guid id = Guid.NewGuid();
    ApiResponseDto<CanteenTableResponseDto> serviceResult = ApiResponseDto<CanteenTableResponseDto>.ErrorResult("Table not found.");

    _canteenTableService.GetByIdAsync(id).Returns(serviceResult);

    // Act
    IActionResult actionResult = await _sut.GetById(id);

    // Assert
    Assert.That(actionResult, Is.InstanceOf<BadRequestObjectResult>());
    BadRequestObjectResult badRequestResult = (BadRequestObjectResult)actionResult;
    Assert.That(badRequestResult.Value, Is.EqualTo(serviceResult));
  }

  [Test]
  public async Task GetById_Invoked_CallsCanteenTableServiceWithSuppliedId()
  {
    // Arrange
    Guid id = Guid.NewGuid();
    _canteenTableService.GetByIdAsync(Arg.Any<Guid>())
      .Returns(ApiResponseDto<CanteenTableResponseDto>.ErrorResult("Table not found."));

    // Act
    await _sut.GetById(id);

    // Assert
    await _canteenTableService.Received(1).GetByIdAsync(id);
  }

  [Test]
  public async Task GetByCanteenId_TablesExist_ReturnsOkWithResult()
  {
    // Arrange
    Guid canteenId = Guid.NewGuid();
    var pagedData = PagedResponseDto<CanteenTableResponseDto>.Create(
      new List<CanteenTableResponseDto> { new() { Id = Guid.NewGuid(), Name = "Table 1" } },
      pageNumber: 1, pageSize: 10, totalRecords: 1);
    ApiResponseDto<PagedResponseDto<CanteenTableResponseDto>> serviceResult = ApiResponseDto<PagedResponseDto<CanteenTableResponseDto>>.SuccessResult(pagedData);

    _canteenTableService.GetByCanteenIdAsync(canteenId).Returns(serviceResult);

    // Act
    IActionResult actionResult = await _sut.GetByCanteenId(canteenId);

    // Assert
    Assert.That(actionResult, Is.InstanceOf<OkObjectResult>());
    OkObjectResult okResult = (OkObjectResult)actionResult;
    Assert.That(okResult.Value, Is.EqualTo(serviceResult));
  }

  [Test]
  public async Task GetByCanteenId_NoTablesExist_ReturnsOkWithEmptyList()
  {
    // Arrange
    Guid canteenId = Guid.NewGuid();
    var pagedData = PagedResponseDto<CanteenTableResponseDto>.Create(new List<CanteenTableResponseDto>(), pageNumber: 1, pageSize: 10, totalRecords: 0);
    ApiResponseDto<PagedResponseDto<CanteenTableResponseDto>> serviceResult = ApiResponseDto<PagedResponseDto<CanteenTableResponseDto>>.SuccessResult(pagedData);

    _canteenTableService.GetByCanteenIdAsync(canteenId).Returns(serviceResult);

    // Act
    IActionResult actionResult = await _sut.GetByCanteenId(canteenId);

    // Assert
    Assert.That(actionResult, Is.InstanceOf<OkObjectResult>());
    OkObjectResult okResult = (OkObjectResult)actionResult;
    Assert.That(okResult.Value, Is.InstanceOf<ApiResponseDto<PagedResponseDto<CanteenTableResponseDto>>>());
    var value = (ApiResponseDto<PagedResponseDto<CanteenTableResponseDto>>)okResult.Value!;
    Assert.That(value.Data!.Data, Is.Empty);
  }

  [Test]
  public async Task GetByCanteenId_GetFails_ReturnsBadRequestWithResult()
  {
    // Arrange
    Guid canteenId = Guid.NewGuid();
    ApiResponseDto<PagedResponseDto<CanteenTableResponseDto>> serviceResult =
      ApiResponseDto<PagedResponseDto<CanteenTableResponseDto>>.ErrorResult("Failed to get tables for canteen.");

    _canteenTableService.GetByCanteenIdAsync(canteenId).Returns(serviceResult);

    // Act
    IActionResult actionResult = await _sut.GetByCanteenId(canteenId);

    // Assert
    Assert.That(actionResult, Is.InstanceOf<BadRequestObjectResult>());
    BadRequestObjectResult badRequestResult = (BadRequestObjectResult)actionResult;
    Assert.That(badRequestResult.Value, Is.EqualTo(serviceResult));
  }

  [Test]
  public async Task GetByCanteenId_Invoked_CallsCanteenTableServiceExactlyOnce()
  {
    // Arrange
    Guid canteenId = Guid.NewGuid();
    var pagedData = PagedResponseDto<CanteenTableResponseDto>.Create(new List<CanteenTableResponseDto>(), pageNumber: 1, pageSize: 10, totalRecords: 0);
    ApiResponseDto<PagedResponseDto<CanteenTableResponseDto>> serviceResult = ApiResponseDto<PagedResponseDto<CanteenTableResponseDto>>.SuccessResult(pagedData);

    _canteenTableService.GetByCanteenIdAsync(canteenId).Returns(serviceResult);

    // Act
    await _sut.GetByCanteenId(canteenId);

    // Assert
    await _canteenTableService.Received(1).GetByCanteenIdAsync(canteenId);
  }

  [Test]
  public async Task Create_CreationSucceeds_ReturnsOkWithResult()
  {
    // Arrange
    CreateCanteenTableDto dto = new() { Name = "New Table" };
    ApiResponseDto<CanteenTableResponseDto> serviceResult = ApiResponseDto<CanteenTableResponseDto>.SuccessResult(
      new CanteenTableResponseDto { Id = Guid.NewGuid(), Name = dto.Name });

    _canteenTableService.CreateCanteenTableAsync(dto).Returns(serviceResult);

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
    CreateCanteenTableDto dto = new() { Name = string.Empty };
    ApiResponseDto<CanteenTableResponseDto> serviceResult = ApiResponseDto<CanteenTableResponseDto>.ErrorResult("Name is required.");

    _canteenTableService.CreateCanteenTableAsync(dto).Returns(serviceResult);

    // Act
    IActionResult actionResult = await _sut.Create(dto);

    // Assert
    Assert.That(actionResult, Is.InstanceOf<BadRequestObjectResult>());
    BadRequestObjectResult badRequestResult = (BadRequestObjectResult)actionResult;
    Assert.That(badRequestResult.Value, Is.EqualTo(serviceResult));
  }

  [Test]
  public async Task Create_Invoked_CallsCanteenTableServiceWithSuppliedDto()
  {
    // Arrange
    CreateCanteenTableDto dto = new() { Name = "Table X" };
    _canteenTableService.CreateCanteenTableAsync(Arg.Any<CreateCanteenTableDto>())
      .Returns(ApiResponseDto<CanteenTableResponseDto>.SuccessResult(new CanteenTableResponseDto()));

    // Act
    await _sut.Create(dto);

    // Assert
    await _canteenTableService.Received(1).CreateCanteenTableAsync(dto);
  }

  [Test]
  public async Task Update_UpdateSucceeds_ReturnsOkWithResult()
  {
    // Arrange
    Guid id = Guid.NewGuid();
    UpdateCanteenTableDto dto = new() { Name = "Renamed Table" };
    ApiResponseDto<CanteenTableResponseDto> serviceResult = ApiResponseDto<CanteenTableResponseDto>.SuccessResult(
      new CanteenTableResponseDto { Id = id, Name = dto.Name });

    _canteenTableService.UpdateCanteenTableAsync(id, dto).Returns(serviceResult);

    // Act
    IActionResult actionResult = await _sut.Update(id, dto);

    // Assert
    Assert.That(actionResult, Is.InstanceOf<OkObjectResult>());
    OkObjectResult okResult = (OkObjectResult)actionResult;
    Assert.That(okResult.Value, Is.EqualTo(serviceResult));
  }

  [Test]
  public async Task Update_TableDoesNotExist_ReturnsBadRequestWithResult()
  {
    // Arrange
    Guid id = Guid.NewGuid();
    UpdateCanteenTableDto dto = new() { Name = "Renamed Table" };
    ApiResponseDto<CanteenTableResponseDto> serviceResult = ApiResponseDto<CanteenTableResponseDto>.ErrorResult("Table not found.");

    _canteenTableService.UpdateCanteenTableAsync(id, dto).Returns(serviceResult);

    // Act
    IActionResult actionResult = await _sut.Update(id, dto);

    // Assert
    Assert.That(actionResult, Is.InstanceOf<BadRequestObjectResult>());
    BadRequestObjectResult badRequestResult = (BadRequestObjectResult)actionResult;
    Assert.That(badRequestResult.Value, Is.EqualTo(serviceResult));
  }

  [Test]
  public async Task Update_Invoked_CallsCanteenTableServiceWithSuppliedIdAndDto()
  {
    // Arrange
    Guid id = Guid.NewGuid();
    UpdateCanteenTableDto dto = new() { Name = "Table Y" };
    _canteenTableService.UpdateCanteenTableAsync(Arg.Any<Guid>(), Arg.Any<UpdateCanteenTableDto>())
      .Returns(ApiResponseDto<CanteenTableResponseDto>.ErrorResult("Table not found."));

    // Act
    await _sut.Update(id, dto);

    // Assert
    await _canteenTableService.Received(1).UpdateCanteenTableAsync(id, dto);
  }

  [Test]
  public async Task UpdateInterface_UpdateSucceeds_ReturnsOkWithResult()
  {
    // Arrange
    Guid id = Guid.NewGuid();
    UpdateCanteenTableInterfaceDto dto = new();
    ApiResponseDto<CanteenTableResponseDto> serviceResult = ApiResponseDto<CanteenTableResponseDto>.SuccessResult(
      new CanteenTableResponseDto { Id = id });

    _canteenTableService.UpdateCanteenTableInterfaceAsync(id, dto).Returns(serviceResult);

    // Act
    IActionResult actionResult = await _sut.UpdateInterface(id, dto);

    // Assert
    Assert.That(actionResult, Is.InstanceOf<OkObjectResult>());
    OkObjectResult okResult = (OkObjectResult)actionResult;
    Assert.That(okResult.Value, Is.EqualTo(serviceResult));
  }

  [Test]
  public async Task UpdateInterface_TableDoesNotExist_ReturnsBadRequestWithResult()
  {
    // Arrange
    Guid id = Guid.NewGuid();
    UpdateCanteenTableInterfaceDto dto = new();
    ApiResponseDto<CanteenTableResponseDto> serviceResult = ApiResponseDto<CanteenTableResponseDto>.ErrorResult("Table not found.");

    _canteenTableService.UpdateCanteenTableInterfaceAsync(id, dto).Returns(serviceResult);

    // Act
    IActionResult actionResult = await _sut.UpdateInterface(id, dto);

    // Assert
    Assert.That(actionResult, Is.InstanceOf<BadRequestObjectResult>());
    BadRequestObjectResult badRequestResult = (BadRequestObjectResult)actionResult;
    Assert.That(badRequestResult.Value, Is.EqualTo(serviceResult));
  }

  [Test]
  public async Task UpdateInterface_Invoked_CallsCanteenTableServiceWithSuppliedIdAndDto()
  {
    // Arrange
    Guid id = Guid.NewGuid();
    UpdateCanteenTableInterfaceDto dto = new();
    _canteenTableService.UpdateCanteenTableInterfaceAsync(Arg.Any<Guid>(), Arg.Any<UpdateCanteenTableInterfaceDto>())
      .Returns(ApiResponseDto<CanteenTableResponseDto>.ErrorResult("Table not found."));

    // Act
    await _sut.UpdateInterface(id, dto);

    // Assert
    await _canteenTableService.Received(1).UpdateCanteenTableInterfaceAsync(id, dto);
  }

  [Test]
  public async Task Delete_DeleteSucceeds_ReturnsOkWithResult()
  {
    // Arrange
    Guid id = Guid.NewGuid();
    ApiResponseDto<bool> serviceResult = ApiResponseDto<bool>.SuccessResult(true);

    _canteenTableService.DeleteCanteenTableAsync(id).Returns(serviceResult);

    // Act
    IActionResult actionResult = await _sut.Delete(id);

    // Assert
    Assert.That(actionResult, Is.InstanceOf<OkObjectResult>());
    OkObjectResult okResult = (OkObjectResult)actionResult;
    Assert.That(okResult.Value, Is.EqualTo(serviceResult));
  }

  [Test]
  public async Task Delete_TableDoesNotExist_ReturnsBadRequestWithResult()
  {
    // Arrange
    Guid id = Guid.NewGuid();
    ApiResponseDto<bool> serviceResult = ApiResponseDto<bool>.ErrorResult("Table not found.");

    _canteenTableService.DeleteCanteenTableAsync(id).Returns(serviceResult);

    // Act
    IActionResult actionResult = await _sut.Delete(id);

    // Assert
    Assert.That(actionResult, Is.InstanceOf<BadRequestObjectResult>());
    BadRequestObjectResult badRequestResult = (BadRequestObjectResult)actionResult;
    Assert.That(badRequestResult.Value, Is.EqualTo(serviceResult));
  }

  [Test]
  public async Task Delete_Invoked_CallsCanteenTableServiceWithSuppliedId()
  {
    // Arrange
    Guid id = Guid.NewGuid();
    _canteenTableService.DeleteCanteenTableAsync(Arg.Any<Guid>())
      .Returns(ApiResponseDto<bool>.ErrorResult("Table not found."));

    // Act
    await _sut.Delete(id);

    // Assert
    await _canteenTableService.Received(1).DeleteCanteenTableAsync(id);
  }
}
