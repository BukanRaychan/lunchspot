using LunchSpot.Core.Models;
using LunchSpot.Infrastructure.Data;
using LunchSpot.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;

namespace LunchSpot.UnitTests.Infrastructure.Repositories;

[TestFixture]
public class YoloSettingRepositoryTest
{
  private AppDbContext _dbContext = null!;
  private YoloSettingRepository _sut = null!;

  [SetUp]
  public void SetUp()
  {
    DbContextOptions<AppDbContext> options = new DbContextOptionsBuilder<AppDbContext>()
      .UseInMemoryDatabase(Guid.NewGuid().ToString())
      .Options;

    _dbContext = new AppDbContext(options);
    _sut = new YoloSettingRepository(_dbContext);
  }

  [TearDown]
  public void TearDown()
  {
    _dbContext.Dispose();
  }

  [Test]
  public async Task GetSettingAsync_NoRowExists_CreatesAndReturnsDefaultSetting()
  {
    // Act
    YoloSetting result = await _sut.GetSettingAsync();

    // Assert
    Assert.Multiple(() =>
    {
      Assert.That(result.ConfidenceThreshold, Is.EqualTo(0.25));
      Assert.That(result.IouThreshold, Is.EqualTo(0.7));
    });
    Assert.That(await _dbContext.YoloSettings.CountAsync(), Is.EqualTo(1));
  }

  [Test]
  public async Task GetSettingAsync_RowExists_ReturnsExistingSetting()
  {
    // Arrange
    YoloSetting existing = new YoloSetting { ConfidenceThreshold = 0.4, IouThreshold = 0.5 };
    _dbContext.YoloSettings.Add(existing);
    await _dbContext.SaveChangesAsync();

    // Act
    YoloSetting result = await _sut.GetSettingAsync();

    // Assert
    Assert.Multiple(() =>
    {
      Assert.That(result.Id, Is.EqualTo(existing.Id));
      Assert.That(result.ConfidenceThreshold, Is.EqualTo(0.4));
      Assert.That(result.IouThreshold, Is.EqualTo(0.5));
    });
    Assert.That(await _dbContext.YoloSettings.CountAsync(), Is.EqualTo(1));
  }

  [Test]
  public async Task UpdateSettingAsync_RowExists_PersistsNewValues()
  {
    // Arrange
    YoloSetting existing = new YoloSetting { ConfidenceThreshold = 0.25, IouThreshold = 0.7 };
    _dbContext.YoloSettings.Add(existing);
    await _dbContext.SaveChangesAsync();

    // Act
    YoloSetting result = await _sut.UpdateSettingAsync(new YoloSetting { ConfidenceThreshold = 0.6, IouThreshold = 0.8 });

    // Assert
    Assert.Multiple(() =>
    {
      Assert.That(result.ConfidenceThreshold, Is.EqualTo(0.6));
      Assert.That(result.IouThreshold, Is.EqualTo(0.8));
    });
    Assert.That(await _dbContext.YoloSettings.CountAsync(), Is.EqualTo(1));
  }

  [Test]
  public async Task UpdateSettingAsync_NoRowExists_CreatesRowWithTheGivenValues()
  {
    // Act
    YoloSetting result = await _sut.UpdateSettingAsync(new YoloSetting { ConfidenceThreshold = 0.6, IouThreshold = 0.8 });

    // Assert
    Assert.Multiple(() =>
    {
      Assert.That(result.ConfidenceThreshold, Is.EqualTo(0.6));
      Assert.That(result.IouThreshold, Is.EqualTo(0.8));
    });
    Assert.That(await _dbContext.YoloSettings.CountAsync(), Is.EqualTo(1));
  }
}
