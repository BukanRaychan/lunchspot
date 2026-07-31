using AutoMapper;
using LunchSpot.Application.Services;
using LunchSpot.Core.DTOs.CanteenTableDto;
using LunchSpot.Core.DTOs.Common;
using LunchSpot.Core.Interfaces;
using LunchSpot.Core.Interfaces.Services;
using LunchSpot.Core.Models;
using NSubstitute;
using NUnit.Framework;

namespace LunchSpot.UnitTests.Application.Services;

[TestFixture]
public class CanteenTableServiceTest
{
  private ICanteenTableRepository _canteenTableRepository = null!;
  private ICanteenRepository _canteenRepository = null!;
  private IMapper _mapper = null!;
  private ITableOccupancyService _tableOccupancyService = null!;
  private CanteenTableService _sut = null!;

  [SetUp]
  public void SetUp()
  {
    _canteenTableRepository = Substitute.For<ICanteenTableRepository>();
    _canteenRepository = Substitute.For<ICanteenRepository>();
    _mapper = Substitute.For<IMapper>();
    _tableOccupancyService = Substitute.For<ITableOccupancyService>();
    _sut = new CanteenTableService(_canteenTableRepository, _canteenRepository, _mapper, _tableOccupancyService);
  }

  [Test]
  public async Task CreateCanteenTableAsync_CanteenDoesNotExist_ReturnsErrorAndDoesNotPersist()
  {
    // Arrange
    CreateCanteenTableDto dto = new() { CanteenId = Guid.NewGuid(), Name = "Table 1" };
    _canteenRepository.IsExist(dto.CanteenId).Returns(false);

    // Act
    ApiResponseDto<CanteenTableResponseDto> result = await _sut.CreateCanteenTableAsync(dto);

    // Assert
    Assert.That(result.Success, Is.False);
    await _canteenTableRepository.DidNotReceiveWithAnyArgs().CreateAsync(default!);
  }

  [Test]
  public async Task CreateCanteenTableAsync_CreationSucceeds_ReturnsSuccessWithMappedResult()
  {
    // Arrange
    CreateCanteenTableDto dto = new() { CanteenId = Guid.NewGuid(), Name = "Table 1" };
    CanteenTable mappedEntity = new() { Name = dto.Name };
    CanteenTable createdEntity = new() { Id = Guid.NewGuid(), Name = dto.Name };

    _canteenRepository.IsExist(dto.CanteenId).Returns(true);
    _mapper.Map<CanteenTable>(dto).Returns(mappedEntity);
    _canteenTableRepository.CreateAsync(mappedEntity).Returns(createdEntity);
    _mapper.Map<CanteenTableResponseDto>(createdEntity).Returns(new CanteenTableResponseDto { Id = createdEntity.Id, Name = dto.Name });

    // Act
    ApiResponseDto<CanteenTableResponseDto> result = await _sut.CreateCanteenTableAsync(dto);

    // Assert
    Assert.Multiple(() =>
    {
      Assert.That(result.Success, Is.True);
      Assert.That(result.Data!.Id, Is.EqualTo(createdEntity.Id));
    });
  }

  [Test]
  public async Task CreateCanteenTableAsync_Called_SetsUpdatedAt()
  {
    // Arrange
    CreateCanteenTableDto dto = new() { CanteenId = Guid.NewGuid(), Name = "Table 1" };
    CanteenTable mappedEntity = new() { Name = dto.Name };

    _canteenRepository.IsExist(dto.CanteenId).Returns(true);
    _mapper.Map<CanteenTable>(dto).Returns(mappedEntity);
    _canteenTableRepository.CreateAsync(Arg.Any<CanteenTable>()).Returns(callInfo => callInfo.Arg<CanteenTable>());
    _mapper.Map<CanteenTableResponseDto>(Arg.Any<CanteenTable>()).Returns(new CanteenTableResponseDto());

    // Act
    await _sut.CreateCanteenTableAsync(dto);

    // Assert
    await _canteenTableRepository.Received(1).CreateAsync(Arg.Is<CanteenTable>(
      t => t.UpdatedAt != default));
  }

  [Test]
  public async Task GetByIdAsync_TableDoesNotExist_ReturnsError()
  {
    // Arrange
    Guid id = Guid.NewGuid();
    _canteenTableRepository.GetById(id).Returns((CanteenTable?)null);

    // Act
    ApiResponseDto<CanteenTableResponseDto> result = await _sut.GetByIdAsync(id);

    // Assert
    Assert.That(result.Success, Is.False);
  }

  [Test]
  public async Task GetByIdAsync_TableExists_ReturnsSuccessWithMappedResult()
  {
    // Arrange
    Guid id = Guid.NewGuid();
    CanteenTable table = new() { Id = id, Name = "Table 1" };
    CanteenTableResponseDto mapped = new() { Id = id, Name = "Table 1" };

    _canteenTableRepository.GetById(id).Returns(table);
    _mapper.Map<CanteenTableResponseDto>(table).Returns(mapped);

    // Act
    ApiResponseDto<CanteenTableResponseDto> result = await _sut.GetByIdAsync(id);

    // Assert
    Assert.Multiple(() =>
    {
      Assert.That(result.Success, Is.True);
      Assert.That(result.Data, Is.EqualTo(mapped));
    });
  }

  [Test]
  public async Task GetPagedAsync_Called_ReturnsSuccessWithPaginationMetadataPreserved()
  {
    // Arrange
    PaginationQueryDto query = new() { PageNumber = 2, PageSize = 5 };
    List<CanteenTable> data = [new() { Name = "Table A" }];
    PagedResponseDto<CanteenTable> repositoryResult = PagedResponseDto<CanteenTable>.Create(data, pageNumber: 2, pageSize: 5, totalRecords: 11);

    _canteenTableRepository.GetPagedAsync(query).Returns(repositoryResult);
    _mapper.Map<List<CanteenTableResponseDto>>(data).Returns([new CanteenTableResponseDto { Name = "Table A" }]);

    // Act
    ApiResponseDto<PagedResponseDto<CanteenTableResponseDto>> result = await _sut.GetPagedAsync(query);

    // Assert
    Assert.That(result.Success, Is.True);
    Assert.Multiple(() =>
    {
      Assert.That(result.Data!.PageNumber, Is.EqualTo(2));
      Assert.That(result.Data.PageSize, Is.EqualTo(5));
      Assert.That(result.Data.TotalRecords, Is.EqualTo(11));
      Assert.That(result.Data.Data, Has.Count.EqualTo(1));
    });
  }

  [Test]
  public async Task GetByCanteenIdAsync_Called_ReturnsSuccessWithPaginationMetadataPreserved()
  {
    // Arrange
    Guid canteenId = Guid.NewGuid();
    List<CanteenTable> data = [new() { Name = "Table A" }];
    PagedResponseDto<CanteenTable> repositoryResult = PagedResponseDto<CanteenTable>.Create(data, pageNumber: 1, pageSize: 10, totalRecords: 1);

    _canteenTableRepository.GetByCanteenId(canteenId).Returns(repositoryResult);
    _mapper.Map<List<CanteenTableResponseDto>>(data).Returns([new CanteenTableResponseDto { Name = "Table A" }]);

    // Act
    ApiResponseDto<PagedResponseDto<CanteenTableResponseDto>> result = await _sut.GetByCanteenIdAsync(canteenId);

    // Assert
    Assert.That(result.Success, Is.True);
    Assert.Multiple(() =>
    {
      Assert.That(result.Data!.PageNumber, Is.EqualTo(1));
      Assert.That(result.Data.PageSize, Is.EqualTo(10));
      Assert.That(result.Data.TotalRecords, Is.EqualTo(1));
      Assert.That(result.Data.Data, Has.Count.EqualTo(1));
    });
  }

  [Test]
  public async Task UpdateCanteenTableAsync_TableDoesNotExist_ReturnsError()
  {
    // Arrange
    Guid id = Guid.NewGuid();
    _canteenTableRepository.GetById(id).Returns((CanteenTable?)null);

    // Act
    ApiResponseDto<CanteenTableResponseDto> result = await _sut.UpdateCanteenTableAsync(id, new UpdateCanteenTableDto());

    // Assert
    Assert.That(result.Success, Is.False);
  }

  [Test]
  public async Task UpdateCanteenTableAsync_UnderlyingUpdateReturnsNull_ReturnsError()
  {
    // Arrange
    Guid id = Guid.NewGuid();
    CanteenTable existing = new() { Id = id, Name = "Old Name" };
    UpdateCanteenTableDto dto = new() { Name = "New Name" };

    _canteenTableRepository.GetById(id).Returns(existing);
    _mapper.Map(dto, existing).Returns(existing);
    _canteenTableRepository.UpdateAsync(id, existing).Returns((CanteenTable?)null);

    // Act
    ApiResponseDto<CanteenTableResponseDto> result = await _sut.UpdateCanteenTableAsync(id, dto);

    // Assert
    Assert.That(result.Success, Is.False);
  }

  [Test]
  public async Task UpdateCanteenTableAsync_UpdateSucceeds_ReturnsSuccessAndBumpsUpdatedAt()
  {
    // Arrange
    Guid id = Guid.NewGuid();
    DateTime originalUpdatedAt = DateTime.UtcNow.AddDays(-1);
    CanteenTable existing = new() { Id = id, Name = "Old Name", UpdatedAt = originalUpdatedAt };
    UpdateCanteenTableDto dto = new() { Name = "New Name" };

    _canteenTableRepository.GetById(id).Returns(existing);
    _mapper.Map(dto, existing).Returns(existing);
    _canteenTableRepository.UpdateAsync(id, Arg.Any<CanteenTable>()).Returns(callInfo => callInfo.ArgAt<CanteenTable>(1));
    _mapper.Map<CanteenTableResponseDto>(Arg.Any<CanteenTable>()).Returns(new CanteenTableResponseDto { Id = id, Name = "New Name" });

    // Act
    ApiResponseDto<CanteenTableResponseDto> result = await _sut.UpdateCanteenTableAsync(id, dto);

    Assert.Multiple(() =>
    {
      // Assert
      Assert.That(result.Success, Is.True);
      Assert.That(existing.UpdatedAt, Is.GreaterThan(originalUpdatedAt));
    });
  }

  [Test]
  public async Task UpdateCanteenTableInterfaceAsync_TableDoesNotExist_ReturnsError()
  {
    // Arrange
    Guid id = Guid.NewGuid();
    _canteenTableRepository.GetById(id).Returns((CanteenTable?)null);

    // Act
    ApiResponseDto<CanteenTableResponseDto> result = await _sut.UpdateCanteenTableInterfaceAsync(id, new UpdateCanteenTableInterfaceDto());

    // Assert
    Assert.That(result.Success, Is.False);
    await _canteenTableRepository.DidNotReceiveWithAnyArgs().UpdateAsync(default, default!);
  }

  [Test]
  public async Task UpdateCanteenTableInterfaceAsync_OverlapsAnotherPlacedTable_ReturnsErrorAndDoesNotPersist()
  {
    // Arrange
    Guid canteenId = Guid.NewGuid();
    Guid id = Guid.NewGuid();
    CanteenTable existing = new() { Id = id, CanteenId = canteenId, ContainerAreaWidth = 100, ContainerAreaHeight = 100 };
    CanteenTable otherTable = new()
    {
      Id = Guid.NewGuid(),
      CanteenId = canteenId,
      InterfacePositionX = 140,
      InterfacePositionY = 100,
      ContainerAreaWidth = 100,
      ContainerAreaHeight = 100
    };
    UpdateCanteenTableInterfaceDto dto = new()
    {
      InterfacePositionX = 100,
      InterfacePositionY = 100,
      ContainerAreaWidth = 100,
      ContainerAreaHeight = 100
    };

    _canteenTableRepository.GetById(id).Returns(existing);
    _canteenTableRepository.GetListByCanteenIdAsync(canteenId).Returns([existing, otherTable]);

    // Act
    ApiResponseDto<CanteenTableResponseDto> result = await _sut.UpdateCanteenTableInterfaceAsync(id, dto);

    // Assert
    Assert.That(result.Success, Is.False);
    await _canteenTableRepository.DidNotReceiveWithAnyArgs().UpdateAsync(default, default!);
  }

  [Test]
  public async Task UpdateCanteenTableInterfaceAsync_NoOverlapWithOtherTables_ReturnsSuccessAndUpdatesFields()
  {
    // Arrange
    Guid canteenId = Guid.NewGuid();
    Guid id = Guid.NewGuid();
    CanteenTable existing = new() { Id = id, CanteenId = canteenId, ContainerAreaWidth = 100, ContainerAreaHeight = 100 };
    CanteenTable otherTable = new()
    {
      Id = Guid.NewGuid(),
      CanteenId = canteenId,
      InterfacePositionX = 500,
      InterfacePositionY = 500,
      ContainerAreaWidth = 100,
      ContainerAreaHeight = 100
    };
    UpdateCanteenTableInterfaceDto dto = new()
    {
      InterfacePositionX = 100,
      InterfacePositionY = 100,
      NSidedPolygon = 4,
      ContainerAreaWidth = 100,
      ContainerAreaHeight = 100
    };

    _canteenTableRepository.GetById(id).Returns(existing);
    _canteenTableRepository.GetListByCanteenIdAsync(canteenId).Returns([existing, otherTable]);
    _canteenTableRepository.UpdateAsync(id, Arg.Any<CanteenTable>()).Returns(callInfo => callInfo.ArgAt<CanteenTable>(1));
    _mapper.Map<CanteenTableResponseDto>(Arg.Any<CanteenTable>()).Returns(new CanteenTableResponseDto { Id = id });

    // Act
    ApiResponseDto<CanteenTableResponseDto> result = await _sut.UpdateCanteenTableInterfaceAsync(id, dto);

    // Assert
    Assert.That(result.Success, Is.True);
    await _canteenTableRepository.Received(1).UpdateAsync(id, Arg.Is<CanteenTable>(t =>
      t.InterfacePositionX == 100 && t.InterfacePositionY == 100 && t.NSidedPolygon == 4));
  }

  [Test]
  public async Task UpdateCanteenTableInterfaceAsync_OnlyOverlapIsItself_ReturnsSuccess()
  {
    // Arrange
    Guid canteenId = Guid.NewGuid();
    Guid id = Guid.NewGuid();
    CanteenTable existing = new()
    {
      Id = id,
      CanteenId = canteenId,
      InterfacePositionX = 100,
      InterfacePositionY = 100,
      ContainerAreaWidth = 100,
      ContainerAreaHeight = 100
    };
    UpdateCanteenTableInterfaceDto dto = new()
    {
      InterfacePositionX = 105,
      InterfacePositionY = 105,
      ContainerAreaWidth = 100,
      ContainerAreaHeight = 100
    };

    _canteenTableRepository.GetById(id).Returns(existing);
    _canteenTableRepository.GetListByCanteenIdAsync(canteenId).Returns([existing]);
    _canteenTableRepository.UpdateAsync(id, Arg.Any<CanteenTable>()).Returns(callInfo => callInfo.ArgAt<CanteenTable>(1));
    _mapper.Map<CanteenTableResponseDto>(Arg.Any<CanteenTable>()).Returns(new CanteenTableResponseDto { Id = id });

    // Act
    ApiResponseDto<CanteenTableResponseDto> result = await _sut.UpdateCanteenTableInterfaceAsync(id, dto);

    // Assert
    Assert.That(result.Success, Is.True);
  }

  [Test]
  public async Task UpdateCanteenTableInterfaceAsync_UnderlyingUpdateReturnsNull_ReturnsError()
  {
    // Arrange
    Guid canteenId = Guid.NewGuid();
    Guid id = Guid.NewGuid();
    CanteenTable existing = new() { Id = id, CanteenId = canteenId, ContainerAreaWidth = 100, ContainerAreaHeight = 100 };
    UpdateCanteenTableInterfaceDto dto = new()
    {
      InterfacePositionX = 100,
      InterfacePositionY = 100,
      ContainerAreaWidth = 100,
      ContainerAreaHeight = 100
    };

    _canteenTableRepository.GetById(id).Returns(existing);
    _canteenTableRepository.GetListByCanteenIdAsync(canteenId).Returns([existing]);
    _canteenTableRepository.UpdateAsync(id, Arg.Any<CanteenTable>()).Returns((CanteenTable?)null);

    // Act
    ApiResponseDto<CanteenTableResponseDto> result = await _sut.UpdateCanteenTableInterfaceAsync(id, dto);

    // Assert
    Assert.That(result.Success, Is.False);
  }

  [Test]
  public async Task DeleteCanteenTableAsync_TableDoesNotExist_ReturnsError()
  {
    // Arrange
    Guid id = Guid.NewGuid();
    _canteenTableRepository.GetById(id).Returns((CanteenTable?)null);

    // Act
    ApiResponseDto<bool> result = await _sut.DeleteCanteenTableAsync(id);

    // Assert
    Assert.That(result.Success, Is.False);
    await _canteenTableRepository.DidNotReceiveWithAnyArgs().DeleteAsync(default);
  }

  [Test]
  public async Task DeleteCanteenTableAsync_TableExists_ReturnsSuccessAndDeletesTable()
  {
    // Arrange
    Guid id = Guid.NewGuid();
    CanteenTable table = new CanteenTable { Id = id, CanteenId = Guid.NewGuid() };
    _canteenTableRepository.GetById(id).Returns(table);

    // Act
    ApiResponseDto<bool> result = await _sut.DeleteCanteenTableAsync(id);

    // Assert
    Assert.Multiple(() =>
    {
      Assert.That(result.Success, Is.True);
      Assert.That(result.Data, Is.True);
    });
    await _canteenTableRepository.Received(1).DeleteAsync(id);
  }
}
