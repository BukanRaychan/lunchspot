using AutoMapper;
using LunchSpot.Application.Services;
using LunchSpot.Core.DTOs.CanteenDto;
using LunchSpot.Core.DTOs.Common;
using LunchSpot.Core.Interfaces;
using LunchSpot.Core.Models;
using NSubstitute;
using NUnit.Framework;

namespace LunchSpot.UnitTests.Application.Services;

[TestFixture]
public class CanteenServiceTest
{
  private ICanteenRepository _canteenRepository = null!;
  private ICameraSettingRepository _cameraSettingRepository = null!;
  private IDetectionOrchestrator _detectionOrchestrator = null!;
  private IMapper _mapper = null!;
  private CanteenService _sut = null!;

  [SetUp]
  public void SetUp()
  {
    _canteenRepository = Substitute.For<ICanteenRepository>();
    _cameraSettingRepository = Substitute.For<ICameraSettingRepository>();
    _detectionOrchestrator = Substitute.For<IDetectionOrchestrator>();
    _mapper = Substitute.For<IMapper>();
    _sut = new CanteenService(_canteenRepository, _cameraSettingRepository, _detectionOrchestrator, _mapper);
  }

  [Test]
  public async Task CreateCanteenAsync_CreationSucceeds_ReturnsSuccessWithMappedResult()
  {
    // Arrange
    CreateCanteenDto dto = new() { Name = "Main Canteen" };
    Canteen mappedEntity = new() { Name = dto.Name };
    Canteen createdEntity = new() { Id = Guid.NewGuid(), Name = dto.Name };

    _mapper.Map<Canteen>(dto).Returns(mappedEntity);
    _canteenRepository.CreateAsync(mappedEntity).Returns(createdEntity);
    _mapper.Map<CanteenResponseDto>(createdEntity).Returns(new CanteenResponseDto { Id = createdEntity.Id, Name = dto.Name });

    // Act
    ApiResponseDto<CanteenResponseDto> result = await _sut.CreateCanteenAsync(dto);

    // Assert
    Assert.Multiple(() =>
    {
      Assert.That(result.Success, Is.True);
      Assert.That(result.Data!.Id, Is.EqualTo(createdEntity.Id));
    });
  }

  [Test]
  public async Task CreateCanteenAsync_Called_SetsCreatedAtAndUpdatedAt()
  {
    // Arrange
    CreateCanteenDto dto = new() { Name = "Main Canteen" };
    Canteen mappedEntity = new() { Name = dto.Name };

    _mapper.Map<Canteen>(dto).Returns(mappedEntity);
    _canteenRepository.CreateAsync(Arg.Any<Canteen>()).Returns(callInfo => callInfo.Arg<Canteen>());
    _mapper.Map<CanteenResponseDto>(Arg.Any<Canteen>()).Returns(new CanteenResponseDto());

    // Act
    await _sut.CreateCanteenAsync(dto);

    // Assert
    await _canteenRepository.Received(1).CreateAsync(Arg.Is<Canteen>(
      c => c.CreatedAt != default && c.UpdatedAt != default));
  }

  [Test]
  public async Task DeleteCanteenAsync_CanteenDoesNotExist_ReturnsError()
  {
    // Arrange
    Guid id = Guid.NewGuid();
    _canteenRepository.IsExist(id).Returns(false);

    // Act
    ApiResponseDto<bool> result = await _sut.DeleteCanteenAsync(id);

    // Assert
    Assert.That(result.Success, Is.False);
    await _canteenRepository.DidNotReceiveWithAnyArgs().DeleteAsync(default);
  }

  [Test]
  public async Task DeleteCanteenAsync_CanteenExists_ReturnsSuccessAndDeletesCanteen()
  {
    // Arrange
    Guid id = Guid.NewGuid();
    _canteenRepository.IsExist(id).Returns(true);

    // Act
    ApiResponseDto<bool> result = await _sut.DeleteCanteenAsync(id);

    // Assert
    Assert.Multiple(() =>
    {
      Assert.That(result.Success, Is.True);
      Assert.That(result.Data, Is.True);
    });
    await _canteenRepository.Received(1).DeleteAsync(id);
  }

  [Test]
  public async Task DeleteCanteenAsync_CanteenHasABoundCamera_StopsTheCamerasDetectionLoop()
  {
    // Arrange
    Guid id = Guid.NewGuid();
    CameraSetting boundCamera = new() { Id = Guid.NewGuid(), CanteenId = id };
    _canteenRepository.IsExist(id).Returns(true);
    _cameraSettingRepository.GetByCanteenId(id).Returns(boundCamera);

    // Act
    await _sut.DeleteCanteenAsync(id);

    // Assert
    await _detectionOrchestrator.Received(1).StopCameraAsync(boundCamera.Id);
  }

  [Test]
  public async Task DeleteCanteenAsync_CanteenHasNoBoundCamera_DoesNotStopAnyDetectionLoop()
  {
    // Arrange
    Guid id = Guid.NewGuid();
    _canteenRepository.IsExist(id).Returns(true);
    _cameraSettingRepository.GetByCanteenId(id).Returns((CameraSetting?)null);

    // Act
    await _sut.DeleteCanteenAsync(id);

    // Assert
    await _detectionOrchestrator.DidNotReceiveWithAnyArgs().StopCameraAsync(default);
  }

  [Test]
  public async Task GetAllCanteensAsync_CanteensExist_ReturnsSuccessWithMappedList()
  {
    // Arrange
    List<Canteen> canteens = [new() { Id = Guid.NewGuid(), Name = "Main Canteen" }];
    List<CanteenResponseDto> mapped = [new() { Name = "Main Canteen" }];

    _canteenRepository.GetAllAsync().Returns(canteens);
    _mapper.Map<List<CanteenResponseDto>>(canteens).Returns(mapped);

    // Act
    ApiResponseDto<List<CanteenResponseDto>> result = await _sut.GetAllCanteensAsync();

    // Assert
    Assert.Multiple(() =>
    {
      Assert.That(result.Success, Is.True);
      Assert.That(result.Data, Is.EquivalentTo(mapped));
    });
  }

  [Test]
  public async Task GetAllCanteensAsync_NoCanteensExist_ReturnsSuccessWithEmptyList()
  {
    // Arrange
    _canteenRepository.GetAllAsync().Returns([]);
    _mapper.Map<List<CanteenResponseDto>>(Arg.Any<List<Canteen>>()).Returns([]);

    // Act
    ApiResponseDto<List<CanteenResponseDto>> result = await _sut.GetAllCanteensAsync();

    // Assert
    Assert.Multiple(() =>
    {
      Assert.That(result.Success, Is.True);
      Assert.That(result.Data, Is.Empty);
    });
  }

  [Test]
  public async Task GetCanteenByIdAsync_CanteenDoesNotExist_ReturnsError()
  {
    // Arrange
    Guid id = Guid.NewGuid();
    _canteenRepository.GetById(id).Returns((Canteen?)null);

    // Act
    ApiResponseDto<CanteenDetailsResponseDto> result = await _sut.GetCanteenByIdAsync(id);

    // Assert
    Assert.That(result.Success, Is.False);
  }

  [Test]
  public async Task GetCanteenByIdAsync_CanteenExists_ReturnsSuccessWithMappedResult()
  {
    // Arrange
    Guid id = Guid.NewGuid();
    Canteen canteen = new() { Id = id, Name = "Main Canteen" };
    CanteenDetailsResponseDto mapped = new() { Id = id, Name = "Main Canteen" };

    _canteenRepository.GetById(id).Returns(canteen);
    _mapper.Map<CanteenDetailsResponseDto>(canteen).Returns(mapped);

    // Act
    ApiResponseDto<CanteenDetailsResponseDto> result = await _sut.GetCanteenByIdAsync(id);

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
    List<Canteen> data = [new() { Name = "Canteen A" }];
    PagedResponseDto<Canteen> repositoryResult = PagedResponseDto<Canteen>.Create(data, pageNumber: 2, pageSize: 5, totalRecords: 11);

    _canteenRepository.GetPagedAsync(query).Returns(repositoryResult);
    _mapper.Map<List<CanteenResponseDto>>(data).Returns([new CanteenResponseDto { Name = "Canteen A" }]);

    // Act
    ApiResponseDto<PagedResponseDto<CanteenResponseDto>> result = await _sut.GetPagedAsync(query);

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
  public async Task UpdateCanteenAsync_CanteenDoesNotExist_ReturnsError()
  {
    // Arrange
    Guid id = Guid.NewGuid();
    _canteenRepository.GetById(id).Returns((Canteen?)null);

    // Act
    ApiResponseDto<CanteenResponseDto> result = await _sut.UpdateCanteenAsync(id, new UpdateCanteenDto());

    // Assert
    Assert.That(result.Success, Is.False);
  }

  [Test]
  public async Task UpdateCanteenAsync_UnderlyingUpdateReturnsNull_ReturnsError()
  {
    // Arrange
    Guid id = Guid.NewGuid();
    Canteen existing = new() { Id = id, Name = "Old Name" };
    UpdateCanteenDto dto = new() { Name = "New Name" };

    _canteenRepository.GetById(id).Returns(existing);
    _mapper.Map(dto, existing).Returns(existing);
    _canteenRepository.UpdateAsync(id, existing).Returns((Canteen?)null);

    // Act
    ApiResponseDto<CanteenResponseDto> result = await _sut.UpdateCanteenAsync(id, dto);

    // Assert
    Assert.That(result.Success, Is.False);
  }

  [Test]
  public async Task UpdateCanteenAsync_UpdateSucceeds_ReturnsSuccessAndBumpsUpdatedAt()
  {
    // Arrange
    Guid id = Guid.NewGuid();
    DateTime originalUpdatedAt = DateTime.UtcNow.AddDays(-1);
    Canteen existing = new() { Id = id, Name = "Old Name", UpdatedAt = originalUpdatedAt };
    UpdateCanteenDto dto = new() { Name = "New Name" };

    _canteenRepository.GetById(id).Returns(existing);
    _mapper.Map(dto, existing).Returns(existing);
    _canteenRepository.UpdateAsync(id, Arg.Any<Canteen>()).Returns(callInfo => callInfo.ArgAt<Canteen>(1));
    _mapper.Map<CanteenResponseDto>(Arg.Any<Canteen>()).Returns(new CanteenResponseDto { Id = id, Name = "New Name" });

    // Act
    ApiResponseDto<CanteenResponseDto> result = await _sut.UpdateCanteenAsync(id, dto);

    Assert.Multiple(() =>
    {
      // Assert
      Assert.That(result.Success, Is.True);
      Assert.That(existing.UpdatedAt, Is.GreaterThan(originalUpdatedAt));
    });
  }
}
