using LunchSpot.Core.DTOs.Common;
using LunchSpot.Core.Models;
using LunchSpot.Infrastructure.Data;
using LunchSpot.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;

namespace LunchSpot.UnitTests.Infrastructure.Repositories;

[TestFixture]
public class CameraSettingRepositoryTest
{
  private AppDbContext _dbContext = null!;
  private CameraSettingRepository _sut = null!;

  [SetUp]
  public void SetUp()
  {
    DbContextOptions<AppDbContext> options = new DbContextOptionsBuilder<AppDbContext>()
      .UseInMemoryDatabase(Guid.NewGuid().ToString())
      .Options;

    _dbContext = new AppDbContext(options);
    _sut = new CameraSettingRepository(_dbContext);
  }

  [TearDown]
  public void TearDown()
  {
    _dbContext.Dispose();
  }

  [Test]
  public async Task CreateAsync_Called_PersistsTheCameraSettingAndReturnsIt()
  {
    // Arrange
    CameraSetting cameraSetting = new() { DeviceName = "New Camera" };

    // Act
    CameraSetting result = await _sut.CreateAsync(cameraSetting);
    CameraSetting? persisted = await _dbContext.CameraSettings.FindAsync(cameraSetting.Id);

    // Assert
    Assert.Multiple(() =>
    {
      Assert.That(result, Is.SameAs(cameraSetting));
      Assert.That(persisted, Is.Not.Null);
    });
  }

  [Test]
  public async Task DeleteAsync_CameraSettingExists_RemovesTheCameraSetting()
  {
    // Arrange
    CameraSetting cameraSetting = new() { DeviceName = "To Delete" };
    _dbContext.CameraSettings.Add(cameraSetting);
    await _dbContext.SaveChangesAsync();

    // Act
    await _sut.DeleteAsync(cameraSetting.Id);

    // Assert
    Assert.That(await _dbContext.CameraSettings.FindAsync(cameraSetting.Id), Is.Null);
  }

  [Test]
  public void DeleteAsync_CameraSettingDoesNotExist_DoesNotThrow()
  {
    // Act & Assert
    Assert.DoesNotThrowAsync(() => _sut.DeleteAsync(Guid.NewGuid()));
  }

  [Test]
  public async Task GetAllAsync_NoCameraSettingsExist_ReturnsEmptyList()
  {
    // Act
    List<CameraSetting> result = await _sut.GetAllAsync();

    // Assert
    Assert.That(result, Is.Empty);
  }

  [Test]
  public async Task GetAllAsync_CameraSettingsExist_ReturnsAllPersistedCameraSettings()
  {
    // Arrange
    _dbContext.CameraSettings.AddRange(
      new CameraSetting { DeviceName = "Camera A" },
      new CameraSetting { DeviceName = "Camera B" });
    await _dbContext.SaveChangesAsync();

    // Act
    List<CameraSetting> result = await _sut.GetAllAsync();

    // Assert
    Assert.That(result, Has.Count.EqualTo(2));
  }

  [Test]
  public async Task GetByCanteenId_CanteenHasCameraSetting_ReturnsCameraSettingForTheGivenCanteen()
  {
    // Arrange
    Guid canteenId = Guid.NewGuid();
    _dbContext.CameraSettings.AddRange(
      new CameraSetting { DeviceName = "Camera A", CanteenId = canteenId },
      new CameraSetting { DeviceName = "Camera B", CanteenId = Guid.NewGuid() });
    await _dbContext.SaveChangesAsync();

    // Act
    CameraSetting? result = await _sut.GetByCanteenId(canteenId);

    // Assert
    Assert.That(result, Is.Not.Null);
    Assert.That(result!.DeviceName, Is.EqualTo("Camera A"));
  }

  [Test]
  public async Task GetByCanteenId_CanteenHasNoCameraSettings_ReturnsNull()
  {
    // Act
    CameraSetting? result = await _sut.GetByCanteenId(Guid.NewGuid());

    // Assert
    Assert.That(result, Is.Null);
  }

  [Test]
  public async Task GetById_CameraSettingDoesNotExist_ReturnsNull()
  {
    // Act
    CameraSetting? result = await _sut.GetById(Guid.NewGuid());

    // Assert
    Assert.That(result, Is.Null);
  }

  [Test]
  public async Task GetById_CameraSettingExists_ReturnsTheMatchingCameraSetting()
  {
    // Arrange
    CameraSetting cameraSetting = new() { DeviceName = "Camera A" };
    _dbContext.CameraSettings.Add(cameraSetting);
    await _dbContext.SaveChangesAsync();

    // Act
    CameraSetting? result = await _sut.GetById(cameraSetting.Id);

    // Assert
    Assert.That(result, Is.Not.Null);
    Assert.That(result!.DeviceName, Is.EqualTo("Camera A"));
  }

  [Test]
  public async Task GetPagedAsync_Called_ReturnsOnlyThePageSizeRequested()
  {
    // Arrange
    for (int i = 0; i < 5; i++)
    {
      _dbContext.CameraSettings.Add(new CameraSetting { DeviceName = $"Camera {i}" });
    }
    await _dbContext.SaveChangesAsync();

    // Act
    PagedResponseDto<CameraSetting> result = await _sut.GetPagedAsync(new PaginationQueryDto { PageNumber = 1, PageSize = 3 });

    Assert.Multiple(() =>
    {
      // Assert
      Assert.That(result.Data, Has.Count.EqualTo(3));
      Assert.That(result.TotalRecords, Is.EqualTo(5));
    });
  }

  [Test]
  public async Task IsExist_CameraSettingDoesNotExist_ReturnsFalse()
  {
    // Act
    bool result = await _sut.IsExist(Guid.NewGuid());

    // Assert
    Assert.That(result, Is.False);
  }

  [Test]
  public async Task IsExist_CameraSettingExists_ReturnsTrue()
  {
    // Arrange
    CameraSetting cameraSetting = new() { DeviceName = "Camera A" };
    _dbContext.CameraSettings.Add(cameraSetting);
    await _dbContext.SaveChangesAsync();

    // Act
    bool result = await _sut.IsExist(cameraSetting.Id);

    // Assert
    Assert.That(result, Is.True);
  }

  [Test]
  public async Task UpdateAsync_CameraSettingDoesNotExist_ReturnsNull()
  {
    // Act
    CameraSetting? result = await _sut.UpdateAsync(Guid.NewGuid(), new CameraSetting { DeviceName = "Doesn't matter" });

    // Assert
    Assert.That(result, Is.Null);
  }

  [Test]
  public async Task UpdateAsync_CameraSettingExists_PersistsTheUpdatedValues()
  {
    // Arrange
    CameraSetting existing = new() { DeviceName = "Old Name" };
    _dbContext.CameraSettings.Add(existing);
    await _dbContext.SaveChangesAsync();

    // Act
    CameraSetting? result = await _sut.UpdateAsync(existing.Id, new CameraSetting { DeviceName = "New Name" });
    CameraSetting? persisted = await _dbContext.CameraSettings.FindAsync(existing.Id);

    // Assert
    Assert.That(result, Is.Not.Null);
    Assert.Multiple(() =>
    {
      Assert.That(result!.DeviceName, Is.EqualTo("New Name"));
      Assert.That(persisted!.DeviceName, Is.EqualTo("New Name"));
    });
  }
}
