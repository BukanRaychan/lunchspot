using AutoMapper;
using LunchSpot.Application.Services;
using LunchSpot.Core.DTOs.CameraDto;
using LunchSpot.Core.DTOs.Common;
using LunchSpot.Core.Interfaces;
using LunchSpot.Core.Models;
using NSubstitute;
using NUnit.Framework;

namespace LunchSpot.UnitTests.Application.Services;

[TestFixture]
public class CameraSettingServiceTest
{
  private ICameraSettingRepository _cameraSettingRepository = null!;
  private ICanteenRepository _canteenRepository = null!;
  private IDetectionOrchestrator _detectionOrchestrator = null!;
  private ICameraDetectionIntervalCache _cameraDetectionIntervalCache = null!;
  private IMapper _mapper = null!;
  private CameraSettingService _sut = null!;

  [SetUp]
  public void SetUp()
  {
    _cameraSettingRepository = Substitute.For<ICameraSettingRepository>();
    _canteenRepository = Substitute.For<ICanteenRepository>();
    _detectionOrchestrator = Substitute.For<IDetectionOrchestrator>();
    _cameraDetectionIntervalCache = Substitute.For<ICameraDetectionIntervalCache>();
    _mapper = Substitute.For<IMapper>();
    _sut = new CameraSettingService(_cameraSettingRepository, _canteenRepository, _detectionOrchestrator, _cameraDetectionIntervalCache, _mapper);
  }

  [Test]
  public async Task GetCameraSettingByIdAsync_CameraSettingDoesNotExist_ReturnsError()
  {
    // Arrange
    Guid id = Guid.NewGuid();
    _cameraSettingRepository.GetById(id).Returns((CameraSetting?)null);

    // Act
    ApiResponseDto<CameraSettingResponseDto> result = await _sut.GetCameraSettingByIdAsync(id);

    Assert.Multiple(() =>
    {
      // Assert
      Assert.That(result.Success, Is.False);
      Assert.That(result.Message, Is.EqualTo("Camera setting not found."));
    });
  }

  [Test]
  public async Task GetCameraSettingByIdAsync_CameraSettingExists_ReturnsSuccess()
  {
    // Arrange
    Guid id = Guid.NewGuid();
    CameraSetting cameraSetting = new() { Id = id };
    CameraSettingResponseDto responseDto = new() { Id = id };

    _cameraSettingRepository.GetById(id).Returns(cameraSetting);
    _mapper.Map<CameraSettingResponseDto>(cameraSetting).Returns(responseDto);

    // Act
    ApiResponseDto<CameraSettingResponseDto> result = await _sut.GetCameraSettingByIdAsync(id);

    // Assert
    Assert.Multiple(() =>
    {
      Assert.That(result.Success, Is.True);
      Assert.That(result.Data, Is.EqualTo(responseDto));
      Assert.That(result.Message, Is.EqualTo("Camera setting retrieved successfully."));
    });
  }

  [Test]
  public async Task GetCameraSettingByCanteenIdAsync_CameraSettingDoesNotExist_ReturnsError()
  {
    // Arrange
    Guid canteenId = Guid.NewGuid();
    _cameraSettingRepository.GetByCanteenId(canteenId).Returns((CameraSetting?)null);

    // Act
    ApiResponseDto<CameraSettingResponseDto> result = await _sut.GetCameraSettingByCanteenIdAsync(canteenId);

    Assert.Multiple(() =>
    {
      // Assert
      Assert.That(result.Success, Is.False);
      Assert.That(result.Message, Is.EqualTo("Camera setting not found for the specified canteen."));
    });
  }

  [Test]
  public async Task GetCameraSettingByCanteenIdAsync_CameraSettingExists_ReturnsSuccess()
  {
    // Arrange
    Guid canteenId = Guid.NewGuid();
    CameraSetting cameraSetting = new() { Id = Guid.NewGuid(), CanteenId = canteenId };
    CameraSettingResponseDto responseDto = new() { Id = cameraSetting.Id, CanteenId = canteenId };

    _cameraSettingRepository.GetByCanteenId(canteenId).Returns(cameraSetting);
    _mapper.Map<CameraSettingResponseDto>(cameraSetting).Returns(responseDto);

    // Act
    ApiResponseDto<CameraSettingResponseDto> result = await _sut.GetCameraSettingByCanteenIdAsync(canteenId);

    // Assert
    Assert.Multiple(() =>
    {
      Assert.That(result.Success, Is.True);
      Assert.That(result.Data, Is.EqualTo(responseDto));
      Assert.That(result.Message, Is.EqualTo("Camera setting retrieved successfully."));
    });
  }

  [Test]
  public async Task CreateCameraSettingAsync_CanteenIdProvidedButCanteenDoesNotExist_ReturnsError()
  {
    // Arrange
    CreateCameraSettingDto dto = new() { CanteenId = Guid.NewGuid(), DeviceName = "Camera" };
    _canteenRepository.IsExist(dto.CanteenId!.Value).Returns(false);

    // Act
    ApiResponseDto<CameraSettingResponseDto> result = await _sut.CreateCameraSettingAsync(dto);

    // Assert
    Assert.That(result.Success, Is.False);
    await _cameraSettingRepository.DidNotReceiveWithAnyArgs().CreateAsync(default!);
  }

  [Test]
  public async Task CreateCameraSettingAsync_CanteenIdIsNotProvided_ReturnsSuccess()
  {
    // Arrange
    CreateCameraSettingDto dto = new() { CanteenId = null, DeviceName = "Camera" };
    CameraSetting mappedEntity = new() { DeviceName = dto.DeviceName };
    CameraSetting createdEntity = new() { Id = Guid.NewGuid(), DeviceName = dto.DeviceName };

    _mapper.Map<CameraSetting>(dto).Returns(mappedEntity);
    _cameraSettingRepository.CreateAsync(mappedEntity).Returns(createdEntity);
    _mapper.Map<CameraSettingResponseDto>(createdEntity).Returns(new CameraSettingResponseDto { Id = createdEntity.Id });

    // Act
    ApiResponseDto<CameraSettingResponseDto> result = await _sut.CreateCameraSettingAsync(dto);

    // Assert
    Assert.That(result.Success, Is.True);
    await _canteenRepository.DidNotReceiveWithAnyArgs().IsExist(default);
  }

  [Test]
  public async Task CreateCameraSettingAsync_CanteenExists_ReturnsSuccess()
  {
    // Arrange
    CreateCameraSettingDto dto = new() { CanteenId = Guid.NewGuid(), DeviceName = "Camera" };
    CameraSetting mappedEntity = new() { DeviceName = dto.DeviceName };
    CameraSetting createdEntity = new() { Id = Guid.NewGuid(), DeviceName = dto.DeviceName };

    _canteenRepository.IsExist(dto.CanteenId!.Value).Returns(true);
    _mapper.Map<CameraSetting>(dto).Returns(mappedEntity);
    _cameraSettingRepository.CreateAsync(mappedEntity).Returns(createdEntity);
    _mapper.Map<CameraSettingResponseDto>(createdEntity).Returns(new CameraSettingResponseDto { Id = createdEntity.Id });

    // Act
    ApiResponseDto<CameraSettingResponseDto> result = await _sut.CreateCameraSettingAsync(dto);

    // Assert
    Assert.Multiple(() =>
    {
      Assert.That(result.Success, Is.True);
      Assert.That(result.Data!.Id, Is.EqualTo(createdEntity.Id));
    });
  }

  [Test]
  public async Task CreateCameraSettingAsync_Called_MarksCreatedCameraSettingAsActive()
  {
    // Arrange
    CreateCameraSettingDto dto = new() { DeviceName = "Camera" };
    CameraSetting mappedEntity = new() { DeviceName = dto.DeviceName, IsActive = false };

    _mapper.Map<CameraSetting>(dto).Returns(mappedEntity);
    _cameraSettingRepository.CreateAsync(Arg.Any<CameraSetting>()).Returns(callInfo => callInfo.Arg<CameraSetting>());
    _mapper.Map<CameraSettingResponseDto>(Arg.Any<CameraSetting>()).Returns(new CameraSettingResponseDto());

    // Act
    await _sut.CreateCameraSettingAsync(dto);

    // Assert
    await _cameraSettingRepository.Received(1).CreateAsync(Arg.Is<CameraSetting>(cs => cs.IsActive));
  }

  [Test]
  public async Task CreateCameraSettingAsync_CreationSucceeds_StartsDetectionForTheCreatedCamera()
  {
    // Arrange
    Guid createdId = Guid.NewGuid();
    CreateCameraSettingDto dto = new() { DeviceName = "Camera" };
    CameraSetting mappedEntity = new() { DeviceName = dto.DeviceName };
    CameraSetting createdEntity = new() { Id = createdId, DeviceName = dto.DeviceName };

    _mapper.Map<CameraSetting>(dto).Returns(mappedEntity);
    _cameraSettingRepository.CreateAsync(mappedEntity).Returns(createdEntity);
    _mapper.Map<CameraSettingResponseDto>(createdEntity).Returns(new CameraSettingResponseDto { Id = createdId });

    // Act
    await _sut.CreateCameraSettingAsync(dto);

    // Assert
    await _detectionOrchestrator.Received(1).StartCameraAsync(createdId);
  }

  [Test]
  public async Task CreateCameraSettingAsync_CreationSucceeds_SeedsTheDetectionIntervalCache()
  {
    // Arrange
    Guid createdId = Guid.NewGuid();
    CreateCameraSettingDto dto = new() { DeviceName = "Camera" };
    CameraSetting mappedEntity = new() { DeviceName = dto.DeviceName };
    CameraSetting createdEntity = new() { Id = createdId, DeviceName = dto.DeviceName, DelayedIntervalSeconds = 7 };

    _mapper.Map<CameraSetting>(dto).Returns(mappedEntity);
    _cameraSettingRepository.CreateAsync(mappedEntity).Returns(createdEntity);
    _mapper.Map<CameraSettingResponseDto>(createdEntity).Returns(new CameraSettingResponseDto { Id = createdId });

    // Act
    await _sut.CreateCameraSettingAsync(dto);

    // Assert
    _cameraDetectionIntervalCache.Received(1).Set(createdId, 7);
  }

  [Test]
  public async Task DeleteCameraSettingAsync_CameraSettingDoesNotExist_ReturnsError()
  {
    // Arrange
    Guid id = Guid.NewGuid();
    _cameraSettingRepository.IsExist(id).Returns(false);

    // Act
    ApiResponseDto<bool> result = await _sut.DeleteCameraSettingAsync(id);

    // Assert
    Assert.That(result.Success, Is.False);
    await _cameraSettingRepository.DidNotReceiveWithAnyArgs().DeleteAsync(default);
  }

  [Test]
  public async Task DeleteCameraSettingAsync_CameraSettingExists_ReturnsSuccessAndDeletesCameraSetting()
  {
    // Arrange
    Guid id = Guid.NewGuid();
    _cameraSettingRepository.IsExist(id).Returns(true);

    // Act
    ApiResponseDto<bool> result = await _sut.DeleteCameraSettingAsync(id);

    // Assert
    Assert.Multiple(() =>
    {
      Assert.That(result.Success, Is.True);
      Assert.That(result.Data, Is.True);
    });
    await _cameraSettingRepository.Received(1).DeleteAsync(id);
  }

  [Test]
  public async Task DeleteCameraSettingAsync_CameraSettingExists_StopsDetectionForTheCamera()
  {
    // Arrange
    Guid id = Guid.NewGuid();
    _cameraSettingRepository.IsExist(id).Returns(true);

    // Act
    await _sut.DeleteCameraSettingAsync(id);

    // Assert
    await _detectionOrchestrator.Received(1).StopCameraAsync(id);
  }

  [Test]
  public async Task DeleteCameraSettingAsync_CameraSettingExists_RemovesFromTheDetectionIntervalCache()
  {
    // Arrange
    Guid id = Guid.NewGuid();
    _cameraSettingRepository.IsExist(id).Returns(true);

    // Act
    await _sut.DeleteCameraSettingAsync(id);

    // Assert
    _cameraDetectionIntervalCache.Received(1).Remove(id);
  }

  [Test]
  public async Task UpdateCameraSettingAsync_CameraSettingDoesNotExist_ReturnsError()
  {
    // Arrange
    Guid id = Guid.NewGuid();
    _cameraSettingRepository.GetById(id).Returns((CameraSetting?)null);

    // Act
    ApiResponseDto<CameraSettingResponseDto> result = await _sut.UpdateCameraSettingAsync(id, new UpdateCameraSettingDto());

    // Assert
    Assert.That(result.Success, Is.False);
  }

  [Test]
  public async Task UpdateCameraSettingAsync_UnderlyingUpdateReturnsNull_ReturnsError()
  {
    // Arrange
    Guid id = Guid.NewGuid();
    CameraSetting existing = new() { Id = id };
    UpdateCameraSettingDto dto = new() { DeviceName = "Renamed" };

    _cameraSettingRepository.GetById(id).Returns(existing);
    _mapper.Map(dto, existing).Returns(existing);
    _cameraSettingRepository.UpdateAsync(id, existing).Returns((CameraSetting?)null);

    // Act
    ApiResponseDto<CameraSettingResponseDto> result = await _sut.UpdateCameraSettingAsync(id, dto);

    // Assert
    Assert.That(result.Success, Is.False);
  }

  [Test]
  public async Task UpdateCameraSettingAsync_UpdateSucceeds_ReturnsSuccess()
  {
    // Arrange
    Guid id = Guid.NewGuid();
    CameraSetting existing = new() { Id = id, DeviceName = "Old Name" };
    CameraSetting updated = new() { Id = id, DeviceName = "New Name" };
    UpdateCameraSettingDto dto = new() { DeviceName = "New Name" };

    _cameraSettingRepository.GetById(id).Returns(existing);
    _mapper.Map(dto, existing).Returns(existing);
    _cameraSettingRepository.UpdateAsync(id, existing).Returns(updated);
    _mapper.Map<CameraSettingResponseDto>(updated).Returns(new CameraSettingResponseDto { Id = id, DeviceName = "New Name" });

    // Act
    ApiResponseDto<CameraSettingResponseDto> result = await _sut.UpdateCameraSettingAsync(id, dto);

    // Assert
    Assert.Multiple(() =>
    {
      Assert.That(result.Success, Is.True);
      Assert.That(result.Data!.DeviceName, Is.EqualTo("New Name"));
    });
  }

  [Test]
  public async Task UpdateCameraSettingAsync_CameraBecomesActive_StartsDetection()
  {
    // Arrange
    Guid id = Guid.NewGuid();
    CameraSetting existing = new() { Id = id, IsActive = false, DevicePath = "path-a" };
    CameraSetting updated = new() { Id = id, IsActive = true, DevicePath = "path-a" };
    UpdateCameraSettingDto dto = new() { IsActive = true, DevicePath = "path-a" };

    _cameraSettingRepository.GetById(id).Returns(existing);
    _mapper.Map(dto, existing).Returns(existing);
    _cameraSettingRepository.UpdateAsync(id, existing).Returns(updated);
    _mapper.Map<CameraSettingResponseDto>(updated).Returns(new CameraSettingResponseDto { Id = id });

    // Act
    await _sut.UpdateCameraSettingAsync(id, dto);

    // Assert
    await _detectionOrchestrator.Received(1).StartCameraAsync(id);
    await _detectionOrchestrator.DidNotReceive().StopCameraAsync(id);
  }

  [Test]
  public async Task UpdateCameraSettingAsync_CameraBecomesInactive_StopsDetection()
  {
    // Arrange
    Guid id = Guid.NewGuid();
    CameraSetting existing = new() { Id = id, IsActive = true, DevicePath = "path-a" };
    CameraSetting updated = new() { Id = id, IsActive = false, DevicePath = "path-a" };
    UpdateCameraSettingDto dto = new() { IsActive = false, DevicePath = "path-a" };

    _cameraSettingRepository.GetById(id).Returns(existing);
    _mapper.Map(dto, existing).Returns(existing);
    _cameraSettingRepository.UpdateAsync(id, existing).Returns(updated);
    _mapper.Map<CameraSettingResponseDto>(updated).Returns(new CameraSettingResponseDto { Id = id });

    // Act
    await _sut.UpdateCameraSettingAsync(id, dto);

    // Assert
    await _detectionOrchestrator.Received(1).StopCameraAsync(id);
    await _detectionOrchestrator.DidNotReceive().StartCameraAsync(id);
  }

  [Test]
  public async Task UpdateCameraSettingAsync_DevicePathChangesWhileActive_RestartsDetection()
  {
    // Arrange
    Guid id = Guid.NewGuid();
    CameraSetting existing = new() { Id = id, IsActive = true, DevicePath = "old-path" };
    CameraSetting updated = new() { Id = id, IsActive = true, DevicePath = "new-path" };
    UpdateCameraSettingDto dto = new() { IsActive = true, DevicePath = "new-path" };

    _cameraSettingRepository.GetById(id).Returns(existing);
    _mapper.Map(dto, existing).Returns(existing);
    _cameraSettingRepository.UpdateAsync(id, existing).Returns(updated);
    _mapper.Map<CameraSettingResponseDto>(updated).Returns(new CameraSettingResponseDto { Id = id });

    // Act
    await _sut.UpdateCameraSettingAsync(id, dto);

    // Assert
    await _detectionOrchestrator.Received(1).StopCameraAsync(id);
    await _detectionOrchestrator.Received(1).StartCameraAsync(id);
  }

  [Test]
  public async Task UpdateCameraSettingAsync_DelayedIntervalSecondsChangesWhileActive_UpdatesCacheWithoutRestarting()
  {
    // Arrange — DelayedIntervalSeconds is now kept live via ICameraDetectionIntervalCache,
    Guid id = Guid.NewGuid();
    CameraSetting existing = new() { Id = id, IsActive = true, DevicePath = "path-a", DelayedIntervalSeconds = 5 };
    CameraSetting updated = new() { Id = id, IsActive = true, DevicePath = "path-a", DelayedIntervalSeconds = 10 };
    UpdateCameraSettingDto dto = new() { IsActive = true, DevicePath = "path-a", DelayedIntervalSeconds = 10 };

    _cameraSettingRepository.GetById(id).Returns(existing);
    _mapper.Map(dto, existing).Returns(existing);
    _cameraSettingRepository.UpdateAsync(id, existing).Returns(updated);
    _mapper.Map<CameraSettingResponseDto>(updated).Returns(new CameraSettingResponseDto { Id = id });

    // Act
    await _sut.UpdateCameraSettingAsync(id, dto);

    // Assert
    _cameraDetectionIntervalCache.Received(1).Set(id, 10);
    await _detectionOrchestrator.DidNotReceive().StopCameraAsync(id);
    await _detectionOrchestrator.DidNotReceive().StartCameraAsync(id);
  }

  [Test]
  public async Task UpdateCameraSettingAsync_StaysActiveWithSameDevicePath_DoesNotStartOrStopDetection()
  {
    // Arrange
    Guid id = Guid.NewGuid();
    CameraSetting existing = new() { Id = id, IsActive = true, DevicePath = "path-a", DeviceName = "Old Name" };
    CameraSetting updated = new() { Id = id, IsActive = true, DevicePath = "path-a", DeviceName = "New Name" };
    UpdateCameraSettingDto dto = new() { IsActive = true, DevicePath = "path-a", DeviceName = "New Name" };

    _cameraSettingRepository.GetById(id).Returns(existing);
    _mapper.Map(dto, existing).Returns(existing);
    _cameraSettingRepository.UpdateAsync(id, existing).Returns(updated);
    _mapper.Map<CameraSettingResponseDto>(updated).Returns(new CameraSettingResponseDto { Id = id });

    // Act
    await _sut.UpdateCameraSettingAsync(id, dto);

    // Assert
    await _detectionOrchestrator.DidNotReceive().StartCameraAsync(Arg.Any<Guid>());
    await _detectionOrchestrator.DidNotReceive().StopCameraAsync(Arg.Any<Guid>());
  }
}
